# ZKInfra
This repo contains the code for my rewrite of [Zero-K-Infrastructure](https://github.com/ZeroK-RTS/Zero-K-Infrastructure).

While the original repo is very mature and stable, with 2 decades of bug fixes and improvements, it is built on top of heavily outdated technologies and coding practices. This repo aims to modernize the infrastructure codebase, with a focus on modularity, performance, and scalability.

## Major Changes
- Core infrastructure is now based on .NET 10
- The entire codebase has been rewritten and adapted to follow modern coding practices and new OOP design patterns.
  - Entire codebase is designed with an N-Tier architecture and Domain-Driven Design (DDD) architecture.
  - This means that the code is now organized into layers (Presentation, Application, Domain, Infrastructure), with clear boundaries between different parts of the system and a focus on the core business logic.
  - This better distinction of concerns allows for better maintainability, scalability, and testability of the codebase. It also makes the codebase more navigable and easier to understand for new developers.
- Server code now predominantly uses a Service-Oriented Architecture (SOA) approach, where the business logic is encapsulated in services that can be easily reused and tested.
- Server code has been decoupled from the database models. This means that the server code no longer has direct dependencies on the database models, making it easier to maintain and test.
- Overall less dependence on static classes and methods, with an emphasis on dependency injection and inversion of control.
- Database code has been rewritten with an emphasis on asynchronous programming. This allows for better performance and scalability.
- The database has been rewritten with first-class compatibility with PostgreSQL.
- The new codebase is designed to be multi-platform both in development and deployment. This means that the server can be run on Linux, and the current dev team won't have to pay for a Windows license to run the server anymore. The codebase is also designed to be easily deployable on cloud platforms like AWS and Azure, which often have better support for Linux-based applications and allow for better scalability.

## Notes
- Secrets class has been deleted. Storing secrets in a database is a huge security risk (sql injection can lead to sensitive secrets being leaked). Secrets are now done through environment variables
- The database schema has been highly redesigned, which might make it incompatible with the old database. A migration tool/script will need to be written to migrate the old database to the new schema. However, the new schema is much more efficient and better designed, so it is largely worth the effort.
