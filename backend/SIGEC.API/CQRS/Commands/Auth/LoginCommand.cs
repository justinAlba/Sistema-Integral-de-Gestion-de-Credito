using MediatR;
using SIGEC.API.Contracts.Auth;

namespace SIGEC.API.CQRS.Commands.Auth;

public record LoginCommand(LoginRequest Request) : IRequest<LoginResponse>;
