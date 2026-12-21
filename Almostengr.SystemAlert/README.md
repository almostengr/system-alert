# System Alert

This library is designed to allow application administrators to display
system alerts or notifications on every page of the application.


## Installation

To install, open a command prompt, navigate to the project, and enter

```bash
dotnet add package Almostengr.SystemAlert
```

The package will install to your project.

### Database

In your ApplicationDbContext class, add the below to use the built in 
entity.

```csharp
public virtual DbSet<AlertMessage> AlertMessages {get;set;}
```

After making the above addition, you will need to add a database migration
so that the new table can be created.


### Program.cs

In your Program.cs file, in the "Builder" section of the file, add the 
below line 

```csharp
builder.Services.AddAlertServices();
```

After adding the above, all of the services that are included in the library
can be called using Dependency Injection (DI) in other services 
and controllers.


### Controller

Create a controller for the actions that you want to allow in your 
application. Methods should call one of the services