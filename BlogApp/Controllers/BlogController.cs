using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlogApp.Controllers;

public class BlogController : Controller
{
    private static readonly List<Post> _posts = new()
    {
        new Post
        {
            Id = 1,
            Title = "Getting Started with ASP.NET Core",
            Author = "Gaile Espinosa",
            Content = @"ASP.NET Core is a cross-platform, high-performance, open-source framework for building modern, cloud-enabled, internet-connected applications. Released by Microsoft as a complete rewrite of the classic ASP.NET framework, it brings a leaner, more modular architecture that runs on Windows, macOS, and Linux alike.

When you create a new ASP.NET Core project, the entry point is Program.cs. This is where you configure your services and build the middleware pipeline. The builder pattern makes it easy to register dependencies, configure authentication, add database contexts, and wire up MVC or Razor Pages — all in one readable place.

The middleware pipeline is one of the most powerful concepts in ASP.NET Core. Every HTTP request flows through a series of middleware components in order. Each component can inspect the request, modify it, pass it along, or short-circuit the pipeline entirely. Built-in middleware handles routing, static files, authentication, CORS, and more. You can also write your own in just a few lines.

Dependency Injection is a first-class citizen in ASP.NET Core. Services are registered with a lifetime — Singleton, Scoped, or Transient — and injected automatically into controllers, services, and middleware via constructors. This makes your code loosely coupled and easy to unit test.

Deploying an ASP.NET Core app is straightforward. You can publish a self-contained executable, deploy to IIS, run in a Docker container, or push directly to Azure App Service. The dotnet publish command bundles everything you need into a single output folder. From there, CI/CD pipelines with GitHub Actions or Azure DevOps can automate the entire process.

Whether you are building a REST API, a server-rendered web app, or a real-time SignalR application, ASP.NET Core gives you a solid, well-documented foundation to build on. The ecosystem is mature, the community is active, and the performance benchmarks consistently place it among the fastest web frameworks available today."
        },
        new Post
        {
            Id = 2,
            Title = "Understanding the MVC Pattern",
            Author = "Eirol Jed Carganilla",
            Content = @"Model-View-Controller, commonly known as MVC, is one of the most widely adopted architectural patterns in software development. It divides an application into three interconnected components, each with a clear responsibility, making codebases easier to maintain, test, and scale.

The Model represents the data and business logic of the application. It is responsible for retrieving data from a database, applying validation rules, and encapsulating the core behavior of the domain. In ASP.NET Core MVC, models are plain C# classes. They can be simple data transfer objects or rich domain entities with methods and computed properties.

The View is the presentation layer. It takes data from the model and renders it as HTML that the browser can display. In ASP.NET Core, views are written using the Razor syntax, which lets you embed C# expressions and control flow directly inside HTML templates. Views should contain as little logic as possible — their job is to display, not to decide.

The Controller acts as the intermediary between the Model and the View. It receives HTTP requests, calls the appropriate model or service to fetch or manipulate data, and then selects a view to render the response. Controllers in ASP.NET Core inherit from the Controller base class and expose public methods called actions, each mapped to a specific route.

One of the key benefits of MVC is testability. Because the three layers are separated, you can write unit tests for your controllers and models without spinning up a web server or a browser. Mock objects can stand in for database calls, making tests fast and reliable.

MVC also pairs naturally with other patterns. Repository pattern abstracts data access behind interfaces. Service layer pattern moves business logic out of controllers into dedicated classes. View models carry only the data a specific view needs, keeping your Razor templates clean and focused. Together, these patterns produce applications that are a pleasure to work with as they grow."
        },
        new Post
        {
            Id = 3,
            Title = "Razor Views In Depth",
            Author = "Emmanuel Oaing",
            Content = @"Razor is the templating engine built into ASP.NET Core. It lets you write HTML with embedded C# code using a clean, minimal syntax. Files end in .cshtml and are compiled at build time, which means syntax errors are caught early and rendering is fast.

The @ symbol is the gateway into C# within a Razor file. A single expression like @Model.Title renders the value inline. Code blocks wrapped in @{ } let you declare variables, call methods, or run loops. Razor is smart enough to figure out where C# ends and HTML begins in most cases, so you rarely need extra delimiters.

The @model directive at the top of a view declares the type of data the view expects. This gives you full IntelliSense support in your editor — autocomplete, type checking, and refactoring all work as expected. Strongly typed views catch mismatches between what the controller passes and what the view expects at compile time rather than at runtime.

Partial views allow you to extract reusable chunks of UI into separate files. A navigation bar, a comment section, or a product card can each live in their own partial and be included anywhere with @Html.Partial or the <partial> tag helper. This keeps your main views focused and avoids repetition.

Tag helpers are one of the most developer-friendly features in Razor. They look like standard HTML attributes but are processed server-side. The asp-controller, asp-action, and asp-route-id attributes on an anchor tag generate the correct URL automatically. The asp-for attribute on an input binds it to a model property and sets the correct name, id, and validation attributes. Tag helpers make forms and links feel natural to write.

Layout files provide a shared shell for your pages. The _Layout.cshtml file defines the HTML structure, navbar, and footer that every page shares. Individual views call @RenderBody() to inject their content into the layout. You can also define named sections with @RenderSection for things like page-specific scripts or sidebars."
        },
        new Post
        {
            Id = 4,
            Title = "Dependency Injection in .NET",
            Author = "Nicholas Jose Alexis",
            Content = @"Dependency Injection, or DI, is a design pattern that removes the responsibility of creating dependencies from a class and hands it to an external container. Instead of a class instantiating its own database connection or email service, those objects are provided from the outside. This simple shift has profound effects on how maintainable and testable your code becomes.

The .NET runtime includes a built-in DI container that is configured in Program.cs. You register services using builder.Services, specifying both the service type and its implementation. The container then resolves and injects those services wherever they are needed — into controllers, middleware, background services, and other registered services.

Service lifetimes control how long an instance lives. A Singleton is created once and shared for the entire lifetime of the application. A Scoped service is created once per HTTP request, making it ideal for database contexts that should not be shared across requests. A Transient service is created fresh every time it is requested, suitable for lightweight, stateless utilities.

Constructor injection is the most common pattern. You declare the dependencies your class needs as constructor parameters, and the DI container fills them in automatically. This makes dependencies explicit and visible. Anyone reading the class immediately knows what it relies on, without having to dig through the implementation.

Interface-based injection is where DI really shines. Instead of depending on a concrete EmailService class, your controller depends on an IEmailService interface. In production you register the real implementation. In tests you register a mock. The controller never knows the difference. This is the foundation of writing code that is genuinely testable.

Advanced scenarios include named options with IOptions<T>, factory-based registrations for services that need runtime parameters, and keyed services introduced in .NET 8 that let you register multiple implementations of the same interface and resolve them by name. The built-in container handles the vast majority of real-world needs, and if you need more, libraries like Autofac or Scrutor integrate seamlessly."
        },
        new Post
        {
            Id = 5,
            Title = "Working with Entity Framework Core",
            Author = "Gaile Espinosa",
            Content = @"Entity Framework Core is the official object-relational mapper for .NET. It bridges the gap between your C# objects and a relational database, letting you query and manipulate data using strongly typed LINQ expressions instead of raw SQL strings. EF Core supports SQL Server, PostgreSQL, MySQL, SQLite, and several other providers.

At the heart of EF Core is the DbContext. This class represents a session with the database and exposes DbSet<T> properties for each entity you want to query. You configure the context in Program.cs by calling builder.Services.AddDbContext<AppDbContext> and providing a connection string. EF Core handles opening and closing connections, managing transactions, and tracking changes automatically.

Migrations are how EF Core keeps your database schema in sync with your C# models. When you add a property to an entity, you run dotnet ef migrations add and EF Core generates a migration file describing the schema change. Running dotnet ef database update applies it. The migration history is stored in the database itself, so the tool always knows which migrations have been applied.

LINQ queries are translated to SQL at runtime. A simple query like context.Posts.Where(p => p.Author == name).OrderBy(p => p.Title).ToList() becomes a parameterized SELECT statement. EF Core's query translator is sophisticated — it handles joins, grouping, projections, and subqueries. For cases where you need raw SQL, you can use FromSqlRaw or ExecuteSqlRaw while still benefiting from EF Core's change tracking.

Change tracking is one of EF Core's most useful features. When you load an entity from the database, EF Core takes a snapshot of its original values. When you call SaveChanges, it compares the current state to the snapshot and generates only the UPDATE statements needed. You do not have to tell EF Core what changed — it figures it out.

Performance tuning in EF Core often comes down to a few key practices: use AsNoTracking for read-only queries to skip the overhead of change tracking, use Select to project only the columns you need instead of loading entire entities, and use Include carefully to avoid N+1 query problems. With these habits in place, EF Core performs well even in high-traffic applications."
        },
    };

    // GET /Blog
    public IActionResult Index() => View(_posts);

    // GET /Blog/Details/{id}
    public IActionResult Details(int id)
    {
        var post = _posts.FirstOrDefault(p => p.Id == id);
        return post is null ? NotFound() : View(post);
    }
}
