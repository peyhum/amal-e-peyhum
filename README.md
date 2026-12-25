# Amal-e-Peyhum

Open source project management for service businesses, as an online app that you host yourself. Made by [Peyhum](https://www.peyhum.com), a finance engineering studio.

It is an early start. What exists today is the set of Blazor components the app will use, a demo of them, and the files to host it on Azure. Sign-in, saved data and projects are not built yet. Names and parameters can still change.

![Gantt view: a bar from start to due for each task, with today marked](docs/images/gantt.png)

| Board | Calendar |
|---|---|
| ![Board view: columns for to do, in progress and done](docs/images/board.png) | ![Calendar view: tasks on the day they are due](docs/images/calendar.png) |

![Table view: tasks grouped by project, with person, status and due date](docs/images/table.png)

These are from the demo. The projects and people are made up.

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

## Host it on Azure

The files in `infra` create one web app and one Azure SQL database. They use no passwords: you and the app both sign in to the database with Microsoft Entra.

**Do not put real work in it yet.** There is no sign-in, so anyone with the address can open it. The app does not use the database yet either: it holds made-up data that is gone after a reload.

You need an Azure subscription and the [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli).

1. Copy `infra/example.bicepparam` to `infra/main.bicepparam` and fill in your values. This gives you the object id:

   ```powershell
   az ad signed-in-user show --query id -o tsv
   ```

2. See what it would create. This changes nothing:

   ```powershell
   az group create --name amal --location canadacentral
   az deployment group what-if --resource-group amal --parameters infra/main.bicepparam
   ```

3. Create it. The web server costs money from this point, so check the [App Service prices](https://azure.microsoft.com/pricing/details/app-service/linux/) first:

   ```powershell
   az deployment group create --resource-group amal --name main --parameters infra/main.bicepparam
   ```

4. Publish the app to it, using the `webAppName` that step 3 shows:

   ```powershell
   dotnet publish samples/Demo -c Release -o publish
   Compress-Archive publish\* publish.zip -Force
   az webapp deploy --resource-group amal --name <webAppName> --src-path publish.zip --type zip
   ```

The database uses Azure's [free offer](https://learn.microsoft.com/azure/azure-sql/database/free-offer) and pauses until the next month if the free amount runs out. Set `freeDatabase` to `false` for a paid one. When the app starts using the database, its identity will also need a user in it. That step will be added here then.

To remove everything, delete the resource group.

## Known gaps

- No sign-in and no saved data yet

- No automated tests yet
- Labels are in English only
- No dark theme

## Who makes it

[Peyhum](https://www.peyhum.com) connects POS, payroll and accounting for multi-location businesses, automates their reporting and builds the analytics that owners decide with. We are building Amal-e-Peyhum in the open, and feedback is welcome in [Issues](https://github.com/peyhum/amal-e-peyhum/issues).

## Licence

MIT. See [LICENSE](LICENSE).

The icons are [Feather](https://github.com/feathericons/feather), under the MIT licence. See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
