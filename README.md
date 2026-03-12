# EnablingNullability

This program is a cli which enables you to enable or disable nullablilty on a per file and project bases
It askes for a base dir
it then drills down looking for all `.csproj`, `.cs` files 
It askes you for if you want to enable/disable nullabilty on the all projects 
and the same for the `.cs` files

This process is not context aware it just operates on files
so if you have other `.csproj`, `.cs` files  they will be modifed
If doing this in a repo it would be best to check the git changes, build, and tests before commiting


You can run it using 
`dotnet run Program.cs`

you can rename `Program.cs` if you want