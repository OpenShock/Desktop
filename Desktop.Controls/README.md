# OpenShock Desktop Controls

The controls and styles OpenShock Desktop's native pages are built from, for modules whose pages are Avalonia
controls. Use them and a module page looks like the rest of the app.

The app ships this assembly, so reference it for compiling only, the same way as Avalonia itself:

```xml
<PackageReference Include="Avalonia" ExcludeAssets="runtime" PrivateAssets="all" />
<PackageReference Include="OpenShock.Desktop.Controls" ExcludeAssets="runtime" PrivateAssets="all" />
```

Use the same version as the OpenShock Desktop you target.

## What's in it

| XAML namespace | Type | What it is |
|---|---|---|
| `using:OpenShock.Desktop.Controls` | `SectionCard` | A titled card with an optional icon and header control (`HeaderContent`), optionally collapsible. |
| | `LabeledRow` | A settings row: a label and description on the left, the control on the right. |
| | `ButtonAssist.Icon` | An icon in front of a button's text. |
| `using:OpenShock.Desktop.Theming` | `IconView` | Draws a Material icon geometry at any size, in the current foreground colour. |
| | `MaterialIcons` | The Material icons the app uses, as geometries (`{x:Static t:MaterialIcons.Settings}`). |
| | `Converters.Upper` | Upper cases text, as the app's buttons and card titles show it. |

The styles come with the app, so they apply to module pages without including anything. Pick them with classes:

- Buttons: `text`, `outlined`, `filled`, plus `primary`, `success`, `warning`, `info`, `tertiary` and `small`
- Inputs: `TextBox.outlined`, `ComboBox.outlined`, `CheckBox.switch`, `CheckBox.mud`
- Layout: `ScrollViewer.page`, `StackPanel.page` (`narrow` for a reading column), `Border.chip` (`info`, `error`),
  `Border.badge`, `Border.alert-info`, `Border.toast`, `RadioButton.segment`, `RadioButton.tab`, `Grid.table-head`, `Grid.table-row`
- Text: `h5`, `h6`, `subtitle2`, `body2`, `caption`, `section-label`, plus `secondary` and `muted`

Colours are resources, so use them as `DynamicResource` (the app swaps some of them for its Midnight theme):
`PrimaryBrush`, `SurfaceBrush`, `BackgroundBrush`, `DividerBrush`, `TextPrimaryBrush`, `TextSecondaryBrush`,
`SuccessBrush`, `WarningBrush`, `ErrorBrush`, `InfoBrush`.

```xml
<UserControl xmlns="https://github.com/avaloniaui"
             xmlns:c="using:OpenShock.Desktop.Controls"
             xmlns:t="using:OpenShock.Desktop.Theming">
    <ScrollViewer Classes="page">
        <StackPanel Classes="page narrow">
            <c:SectionCard Header="Connection" Icon="{x:Static t:MaterialIcons.Settings}">
                <c:LabeledRow Label="Enabled" Description="Connect when the app starts.">
                    <CheckBox Classes="switch" />
                </c:LabeledRow>
            </c:SectionCard>
        </StackPanel>
    </ScrollViewer>
</UserControl>
```
