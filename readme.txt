# Sample EF Core Creation/Access and Microservices project

## Notes:

### Domain Events
Domain events are stored on the aggregate. For simplicity, the domain events are published in the override SaveChanges() method on the DbContext. In a real-world application of course this wouldn't be the correct method, for one, it's coupling the database interactions with messaging, kinda breaks SRP. Idealy, an Outbox pattern should be followed, where the domain event is saved, to database table for example, where a background service can poll and process them, marking them as done when its gone successfully. This means that on an application failure the messages aren't lost and can be retried once the system is in a stable state. 

### Database Id's
Guid's throughout here since its just a test project. This gives the ability to create a new object easily with new Guid.NewGuid. In production projects integer primary keys would be used, 4 bytes vs 16 bytes, better performance for queries etc.  

### Shared.Kernel:
IDomainEvents inherit from INotifcation, which is from MediatR, just to reduce some extra bloat for this test project. Okay as its fairly lightweight but an extra dependancy nonetheless. Idealy, would create separate events then inherit from INotification within the application layers. 

### Infrastructure:
Using MediatR for Domain messaging (inner-service messaging) and masstransit via RabbitMQ for cross-service communication. MediatR isn't necessary, however it does offer a nice decoupled approach. Could have the CommandHandlers and QueryHandlers in the endpoints directly for example. MediatR also has some other interesting features like pipeline behaviours. Again, not necessary at all. Another useful feature is the notifications so we can subscribe/publish the Domain Events. Means that the aggregates can publish events without needing to care about implementation details of what is subscibing to them. 

### CQRS:
Followed a CQRS pattern here, separating read and writes into queries and commands respectively. This helps keep the folder structure clean and separate responibility. We could go further and separate the repository into separete WriteRepository and ReadRepository. 

### Gateway and Logging: 
using Ocelot for a very simple implementation of routing, achieved via config files.Gateway should also implement service discovery (services register to the service discovery rather than static ports), load-balancer, circuit break etc.
Masstransit does append a CorrelationId to each message, OpenTelemetry is the best way to have a full end-to-end trace. 
 
##
## References
(DDD, Microservice architecture)
https://www.milanjovanovic.tech/
I've been following Milan for a few years now and it's one of the resources I've used to learn about DDD/Microservice architecture. 
It's provided me a good foundation to build upon 

Ocelot (for gateway)
https://dotnetfullstackdev.medium.com/api-gateway-in-net-microservice-architecture-411cdf52c22d

(masstransit)
https://dev.to/stevsharp/masstransit-in-aspnet-core-a-practical-guide-to-event-driven-net-c4k
