using BugTracker.Api.Dtos;
using BugTracker.Api.Entities;
using FluentValidation;

namespace BugTracker.Api.Validators;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().Length(3, 100).WithMessage("Ad soyad 3-100 karakter olmalıdır.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(150).WithMessage("Geçerli bir e-posta girin.");
        RuleFor(x => x.Password).NotEmpty().Length(8, 64).WithMessage("Parola 8-64 karakter olmalıdır.")
            .Matches(@"\d").WithMessage("Parola en az bir rakam içermelidir.");
    }
}

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("E-posta zorunludur.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Parola zorunludur.");
    }
}

public class CreateBugDtoValidator : AbstractValidator<CreateBugDto>
{
    public CreateBugDtoValidator()
    {
        RuleFor(x => x.ProjectId).GreaterThan(0).WithMessage("Proje seçin.");
        RuleFor(x => x.FoundInReleaseId).GreaterThan(0).WithMessage("Hatanın görüldüğü sürümü seçin.");
        RuleFor(x => x.Title).NotEmpty().Length(5, 150).WithMessage("Başlık 5-150 karakter olmalıdır.");
        RuleFor(x => x.Description).NotEmpty().Length(10, 2000).WithMessage("Açıklama 10-2000 karakter olmalıdır.");
        RuleFor(x => x.StepsToReproduce).NotEmpty().Length(10, 2000).WithMessage("Tekrarlama adımları 10-2000 karakter olmalıdır.");
        RuleFor(x => x.Environment).NotEmpty().MaximumLength(100).WithMessage("Ortam bilgisi zorunludur (en fazla 100 karakter).");
        RuleFor(x => x.Severity).Must(s => BugSeverity.All.Contains(s))
            .WithMessage("Önem derecesi Low, Medium, High veya Critical olmalıdır.");
    }
}

public class ChangeStatusDtoValidator : AbstractValidator<ChangeStatusDto>
{
    public ChangeStatusDtoValidator()
    {
        RuleFor(x => x.Status).Must(s => BugStatus.All.Contains(s)).WithMessage("Geçersiz durum.");
        RuleFor(x => x.Note).MaximumLength(2000).WithMessage("Not en fazla 2000 karakter olabilir.");
    }
}

public class AssignBugDtoValidator : AbstractValidator<AssignBugDto>
{
    public AssignBugDtoValidator() => RuleFor(x => x.DeveloperId).GreaterThan(0).WithMessage("Geliştirici seçin.");
}

public class AddCommentDtoValidator : AbstractValidator<AddCommentDto>
{
    public AddCommentDtoValidator() =>
        RuleFor(x => x.Text).NotEmpty().MaximumLength(2000).WithMessage("Yorum 1-2000 karakter olmalıdır.");
}

public class CreateProjectDtoValidator : AbstractValidator<CreateProjectDto>
{
    public CreateProjectDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(3, 100).WithMessage("Proje adı 3-100 karakter olmalıdır.");
        RuleFor(x => x.Code).NotEmpty().Matches("^[A-Za-z0-9]{2,10}$").WithMessage("Proje kodu 2-10 harf veya rakam olmalıdır.");
    }
}

public class CreateReleaseDtoValidator : AbstractValidator<CreateReleaseDto>
{
    public CreateReleaseDtoValidator()
    {
        RuleFor(x => x.Version).NotEmpty().Matches(@"^\d{1,4}\.\d{1,4}\.\d{1,4}$")
            .WithMessage("Sürüm 1.2.0 biçiminde olmalıdır.");
        RuleFor(x => x.Notes).MaximumLength(1000).WithMessage("Sürüm notu en fazla 1000 karakter olabilir.");
    }
}

public class UpdateRoleDtoValidator : AbstractValidator<UpdateRoleDto>
{
    public UpdateRoleDtoValidator() =>
        RuleFor(x => x.Role).Must(r => Roles.All.Contains(r)).WithMessage("Rol TESTER, DEVELOPER veya ADMIN olmalıdır.");
}
