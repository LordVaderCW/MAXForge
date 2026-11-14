using System;
using System.Drawing;

namespace MAXForge
{
    // Settings-only snapshots: never contain project models or source buffers.
    public sealed class MAXForgeWorkspace
    {
        public string Name { get; set; }
        public int Version { get; set; }
        public double SidebarFraction { get; set; }
        public double EditorFraction { get; set; }
        public double OutputFraction { get; set; }
        public MAXForgeWorkspaceGroup Editors { get; set; }
        public MAXForgeWorkspaceGroup Tools { get; set; }
        public MAXForgeWorkspace()
        {
            Version = 1;
            SidebarFraction = 0.18; EditorFraction = 0.72; OutputFraction = 0.8;
            Editors = new MAXForgeWorkspaceGroup(); Tools = new MAXForgeWorkspaceGroup();
        }
        public MAXForgeWorkspace Clone()
        {
            MAXForgeWorkspace result = (MAXForgeWorkspace)MemberwiseClone();
            result.Editors = Editors == null ? new MAXForgeWorkspaceGroup() : Editors.Clone();
            result.Tools = Tools == null ? new MAXForgeWorkspaceGroup() : Tools.Clone();
            return result;
        }
    }

    public sealed class MAXForgeWorkspaceGroup
    {
        // 0: tabs, 1: left/right, 2: top/bottom. Unknown modes restore as tabs.
        public int Mode { get; set; }
        public bool SecondFirst { get; set; }
        public bool SecondActive { get; set; }
        public double SplitFraction { get; set; }
        public bool FirstFloating { get; set; }
        public bool SecondFloating { get; set; }
        public Rectangle FirstBounds { get; set; }
        public Rectangle SecondBounds { get; set; }
        public MAXForgeWorkspaceGroup() { SplitFraction = 0.5; }
        public MAXForgeWorkspaceGroup Clone() { return (MAXForgeWorkspaceGroup)MemberwiseClone(); }
    }
}
