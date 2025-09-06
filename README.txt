This program includes a service ITimeProvider that provides the current time which is
then used by TimeController, via construction injection, to display the time.

The service is registered as a singleton to ensure only one instance is created
for the app.

Simplified navigation through files by adding a tab to view the Time page.

Unit tests are written using Moq.
 