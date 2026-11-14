using System;
using MAXForge.Core;
using MaxForge.Language;

namespace MAXForge.Designer
{
    public partial class MAXForgeRolloutCanvas
    {
        private ProjectSources editableAssetSources;
        private ProjectFloaterProjection editableAssets;

        public void SetEditableAssets(ProjectSources sources, ProjectFloaterProjection assets)
        {
            editableAssetSources = sources;
            editableAssets = assets;
            foreach (MAXForgeDesignerControl visual in visualControls.Values) ApplyEditableAssets(visual);
        }

        private void ApplyEditableAssets(MAXForgeDesignerControl visual)
        {
            MAXForgeControlDefinition control = visual.Definition;
            string image = null, mask = null, previewText = null;
            if (editableAssets != null)
            {
                editableAssets.ImagePaths.TryGetValue(control.Id, out image);
                editableAssets.MaskPaths.TryGetValue(control.Id, out mask);
                editableAssets.TextValues.TryGetValue(control.Id, out previewText);
            }
            control.PreviewText = previewText;
            control.PreviewImagePath = image ?? String.Empty;
            control.PreviewMaskPath = mask ?? String.Empty;
            control.ImagePreviewStatus = String.IsNullOrWhiteSpace(control.Images) && String.IsNullOrWhiteSpace(control.ImageFileName) ?
                "No image expression" : image == null ? "Unresolved or ambiguous packaged asset" : "Packaged image resolved";
            visual.SetPreviewAssets(FindEditableAsset(image), FindEditableAsset(mask));
        }

        private ProjectPackageAsset FindEditableAsset(string path)
        {
            if (path != null && editableAssetSources != null)
                foreach (ProjectPackageAsset asset in editableAssetSources.Assets)
                    if (String.Equals(asset.Path, path, StringComparison.OrdinalIgnoreCase)) return asset;
            return null;
        }
    }
}
