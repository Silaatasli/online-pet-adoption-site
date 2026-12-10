namespace PetAdoption.Domain;

public record ApplicantDetails(
    string Name,
    string Phone,
    string Email,
    string Address,
    string HomeType,
    string OtherPets,
    string Experience,
    string Reason);
