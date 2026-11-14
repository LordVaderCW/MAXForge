using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using MAXForge.Core;
using MAXForge.Compiler;
using MaxForge.Language;
using MaxForge.MaxScriptAPI;

namespace MAXForge
{
    public partial class MainForm
    {
        private List<ApiSymbol> eventCatalog;
        private string selectedEventName;

        private void LoadEventCatalog(object sender, EventArgs e)
        {
            BackgroundWorker worker = new BackgroundWorker();
            worker.DoWork += delegate(object s, DoWorkEventArgs args)
            {
                List<ApiSymbol> events = new List<ApiSymbol>();
                foreach (ApiSearchResult result in BuiltInApiCatalog.Load().Search(String.Empty, ApiSymbolKind.Event, null))
                    events.Add(result.Symbol);
                args.Result = events;
            };
            worker.RunWorkerCompleted += delegate(object s, RunWorkerCompletedEventArgs args)
            {
                worker.Dispose();
                if (IsDisposed || Disposing || !IsHandleCreated) return;
                try
                {
                    BeginInvoke(new MethodInvoker(delegate
                    {
                        if (IsDisposed || Disposing) return;
                        if (args.Error != null) { WriteOutput("Events catalogue unavailable: " + args.Error.Message); return; }
                        eventCatalog = (List<ApiSymbol>)args.Result;
                        RefreshEvents();
                    }));
                }
                catch (InvalidOperationException) { if (!IsDisposed && !Disposing && IsHandleCreated) throw; }
            };
            worker.RunWorkerAsync();
        }

        private void EventTargetChanged(object sender, EventArgs e) { RefreshEvents(); }

        private void RefreshEvents()
        {
            if (propertyGridEvents == null) return;
            MAXForgeControlDefinition control = propertyGrid1.SelectedObject as MAXForgeControlDefinition;
            MAXForgeRollout targetRollout = propertyGrid1.SelectedObject as MAXForgeRollout;
            if (control != null && currentRollout != null && currentRollout.FindControl(control.Name) == control)
                targetRollout = currentRollout;
            EventProperty old = propertyGridEvents.SelectedGridItem == null ? null : propertyGridEvents.SelectedGridItem.PropertyDescriptor as EventProperty;
            if (old != null) selectedEventName = old.Name;
            propertyGridEvents.SelectedObject = null;
            buttonEditEvent.Enabled = false;
            labelEvents.Text = "  Events";
            if (targetRollout == null || !HasSourceDocument) return;
            string target = control == null ? targetRollout.Name : control.Name;
            labelEvents.Text = "  Events - " + target;
            if (eventCatalog == null) { labelEvents.Text += " (loading...)"; return; }
            // Never offer stale handler offsets while source analysis is catching up.
            if (designerTree == null || designerTree.Source.Text != currentProject.SourceDocument)
            { labelEvents.Text += " (updating...)"; return; }
            SyntaxNode declaration = RolloutSourceProjection.FindDeclaration(designerTree.Root, targetRollout.Name, targetRollout.SourceOwner);
            if (declaration == null) return;
            string type = control == null ? "rollout" : control.ControlType;
            Dictionary<string, EventProperty> rows = new Dictionary<string, EventProperty>(StringComparer.OrdinalIgnoreCase);
            foreach (ApiSymbol symbol in eventCatalog)
                if (String.Equals(symbol.Owner, type, StringComparison.OrdinalIgnoreCase) && !rows.ContainsKey(symbol.Name))
                    rows.Add(symbol.Name, new EventProperty(symbol.Name, symbol));
            foreach (SyntaxNode handler in MAXForgeEventEditor.Handlers(declaration, target))
            {
                string name = handler.Children[1].Name;
                EventProperty row;
                if (!rows.TryGetValue(name, out row)) { row = new EventProperty(name, null); rows.Add(name, row); }
                row.Count++;
            }
            if (rows.Count == 0) { labelEvents.Text += " (none documented)"; return; }
            propertyGridEvents.SelectedObject = new EventProperties(rows.Values);
            GridItem selected = propertyGridEvents.SelectedGridItem;
            if (selectedEventName != null && selected != null)
            {
                while (selected.Parent != null) selected = selected.Parent;
                foreach (GridItem item in selected.GridItems)
                    if (item.PropertyDescriptor != null && item.PropertyDescriptor.Name == selectedEventName)
                    { propertyGridEvents.SelectedGridItem = item; break; }
            }
            EventRowChanged(null, null);
        }

        private void EventRowChanged(object sender, SelectedGridItemChangedEventArgs e)
        {
            EventProperty row = SelectedEvent();
            buttonEditEvent.Enabled = row != null && row.Count < 2;
            buttonEditEvent.Text = row != null && row.Count > 0 ? "Edit Handler" : "Create Handler";
        }

        private void EditSelectedEvent(object sender, EventArgs e)
        {
            EventProperty row = SelectedEvent();
            if (row == null || currentRollout == null || !HasSourceDocument) return;
            MAXForgeControlDefinition control = propertyGrid1.SelectedObject as MAXForgeControlDefinition;
            MAXForgeRollout selectedRollout = propertyGrid1.SelectedObject as MAXForgeRollout;
            if (control == null && selectedRollout == null) return;
            MAXForgeRollout ownerRollout = selectedRollout ?? currentRollout;
            string rolloutName = ownerRollout.Name, owner = ownerRollout.SourceOwner;
            string target = control == null ? selectedRollout.Name : control.Name;
            try
            {
                FlushDesignerChanges();
                string before = currentProject.SourceDocument;
                SourceSpan selection;
                string after = MAXForgeEventEditor.OpenOrCreate(before, rolloutName, owner, target, row.Name, row.Template, out selection);
                richTextBoxScript.ApplySourceChange(before, after);
                SelectEditorPage(tabPageScript);
                richTextBoxScript.SelectSource(selection.Start, selection.Length);
                richTextBoxScript.Focus();
                statusLabel.Text = (before == after ? "Editing " : "Created ") + target + "." + row.Name;
                RefreshEvents();
            }
            catch (InvalidOperationException error)
            { statusLabel.Text = "Handler edit not applied: " + error.Message; WriteOutput(statusLabel.Text); }
        }

        private EventProperty SelectedEvent()
        {
            GridItem item = propertyGridEvents.SelectedGridItem;
            if (item == null || item.PropertyDescriptor == null || propertyGridEvents.SelectedObject == null) return null;
            // PropertyGrid can retain a GridItem descriptor across SelectedObject changes.
            // Resolve its name against the current source snapshot before acting on status.
            return TypeDescriptor.GetProperties(propertyGridEvents.SelectedObject)[item.PropertyDescriptor.Name] as EventProperty;
        }

        private sealed class EventProperties : CustomTypeDescriptor
        {
            private readonly PropertyDescriptorCollection properties;
            public EventProperties(IEnumerable<EventProperty> rows)
            {
                List<PropertyDescriptor> list = new List<PropertyDescriptor>();
                foreach (EventProperty row in rows) list.Add(row);
                properties = new PropertyDescriptorCollection(list.ToArray(), true);
            }
            public override PropertyDescriptorCollection GetProperties() { return properties; }
            public override PropertyDescriptorCollection GetProperties(Attribute[] attributes) { return properties; }
            public override object GetPropertyOwner(PropertyDescriptor descriptor) { return this; }
        }
        private sealed class EventProperty : PropertyDescriptor
        {
            public readonly ApiSymbol Template;
            public int Count;
            public EventProperty(string name, ApiSymbol template) : base(name, null) { Template = template; }
            public override string Description
            {
                get
                {
                    if (Count > 1) return "Duplicate handlers exist. Resolve them in the source editor.";
                    if (Template == null) return "Existing source handler. No documented template is available for this event.";
                    string text = Template.Signature + Environment.NewLine + Template.Description;
                    foreach (ApiEvidence evidence in Template.Evidence) text += Environment.NewLine + evidence.Notes + Environment.NewLine + evidence.Source;
                    return text;
                }
            }
            public override Type ComponentType { get { return typeof(EventProperties); } }
            public override Type PropertyType { get { return typeof(string); } }
            public override bool IsReadOnly { get { return true; } }
            public override object GetValue(object component) { return Count > 1 ? "Duplicate handlers" : Count == 1 ? "Defined" : "Not implemented"; }
            public override void SetValue(object component, object value) { }
            public override bool CanResetValue(object component) { return false; }
            public override void ResetValue(object component) { }
            public override bool ShouldSerializeValue(object component) { return false; }
        }
    }
}
