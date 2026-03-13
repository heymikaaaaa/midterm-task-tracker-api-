# Integration Choice for Future NotificationService

For a future `NotificationService`, I would choose an asynchronous integration pattern instead of a synchronous HTTP call.

When `OnTaskCompleted` is triggered, the Task Service should publish an event message such as `TaskCompleted` to a message broker like RabbitMQ. A separate NotificationService can subscribe to that event and send the email independently.

This approach is better than direct HTTP/REST because:

- the Task Service is not blocked while waiting for email delivery;
- temporary NotificationService failures do not break task completion;
- retries and scaling are easier to manage;
- the architecture stays loosely coupled and more suitable for microservices.

Synchronous HTTP/REST could still be useful for simple internal queries, but for business events like task completion, RabbitMQ or another message broker is the safer and more scalable choice.
