# MonkeOS Custom Page Template

**For a mod that uses MonkeOS for better info check out my [WhoIstalking](https://github.com/brady55435/WhoisTalking) for more understanding**

Official starter template showing how third-party Gorilla Tag mods can register their own interactive screens inside [MonkeOS](https://github.com/brady55435/MonkeOS) (works in both **MonkeOS** and the **Computer Interface (`CI`)** theme).

## How to Make a MonkeOS Custom Page

1. **Mark your assembly as scannable** in `Plugin.cs`:
   ```csharp
   using GorillaComputer.Models;

   [assembly: ComputerScannable]
   ```

2. **Create a class inheriting `ComputerScreen`** with `[ComputerCustomScreen]` (see `ExampleScreen.cs`):
   ```csharp
   using GorillaComputer.Behaviours;
   using GorillaComputer.Models;

   [ComputerCustomScreen]
   public class ExampleScreen : ComputerScreen
   {
       public override string Title => "My Mod";
       public override string Summary => "[1] Toggle Something";

       public override string GetContent()
       {
           return "Hello from my custom MonkeOS page!";
       }

       public override void ProcessScreen(KeyBinding key)
       {
           if (key == KeyBinding.one)
           {
               // Handle key press, then refresh the screen:
               UpdateScreen();
           }
       }
   }
   ```

3. **Reference `MonkeOS.dll`** in your `.csproj` and drop your compiled `.dll` into `BepInEx\plugins\`. MonkeOS will automatically discover every `[ComputerCustomScreen]` class in your assembly and add it to the menu.

## Building

1. Open `MonkeOSTemplate.csproj` and set `<GamePath>` to your Gorilla Tag installation folder.
2. Make sure `MonkeOS.dll` is installed in `BepInEx\plugins\MonkeOS\MonkeOS.dll`.
3. Build with:
   ```powershell
   dotnet build -c Release
   ```


