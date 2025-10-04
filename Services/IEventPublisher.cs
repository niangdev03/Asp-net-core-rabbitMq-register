namespace UserRegistration.API.Services;

public interface IEventPublisher
{
    void PublishUserRegistered(DTOs.UserRegisteredEvent userEvent);
}