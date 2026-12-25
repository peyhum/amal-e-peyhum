# Amal-e-Peyhum

Blazor components for project management: a board, a Gantt chart, a calendar and a task table, with the buttons, menus, tabs, forms and dialogs around them.

It is version 0.1, an early start. Names and parameters can still change, and there is no NuGet package yet.

## See it

You need the .NET 10 SDK or later.

```powershell
dotnet run --project samples/Demo
```

Open <http://localhost:5200>. The demo data is made up, and nothing is saved.

## Use it

1. Reference `src/AmalEPeyhum/AmalEPeyhum.csproj` from a Blazor app with interactive rendering.
2. Add the styles and the script to `App.razor`:

   ```html
   <link rel="stylesheet" href="_content/AmalEPeyhum/amal.css" />
   <script src="_content/AmalEPeyhum/amal.js"></script>
   ```

3. Put the components inside an element with the class `amal`:

   ```razor
   @using AmalEPeyhum

   <div class="amal">
       <WorkBoard Items="items" OnOpen="Open" OnMove="Move" />
   </div>
   ```

Make a `WorkItem` from each of your own records. The components never save anything. They tell you what happened, you save it, and you pass the new items back.

```csharp
var item = new WorkItem(task.Id.ToString(), task.Title)
{
    Status = "in_progress", Start = task.Start, Due = task.Due, Project = "New website", Person = "Sana",
};
```

## Components

| Component | What it does |
|---|---|
| `WorkBoard` | A column for each status. Move a card by dragging, or with Shift and the left or right arrow |
| `WorkGantt` | A bar from start to due for each item |
| `WorkCalendar` | A month, with each item on its due date |
| `WorkTable` | Rows with a tick box, in groups if you give `GroupBy` |
| `Dialog`, `FormField`, `FormValues` | A form in a centred dialog |
| `DropMenu`, `MenuItem`, `Tabs`, `NavItem` | Menus and navigation |
| `ToolButton`, `IconButton`, `Icon` | Buttons and icons |
| `InfoCard`, `DetailLine` | Parts of a record page |

For your own steps, pass a list of `WorkStatus` to `Statuses`.

## Change the look

The colours are grey by default. Set the `--amal-` variables to use your own:

```css
.amal { --amal-button-primary: #0f766e; --amal-button-primary-border: #0f766e; --amal-accent: #0f766e; }
```

The font is Inter when the page loads it, and the system font otherwise.

## Known gaps

- No automated tests yet
- Labels are in English only
- No dark theme

The icons are [Feather](https://github.com/feathericons/feather), under the MIT licence. See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
