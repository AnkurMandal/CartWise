using System.ComponentModel.DataAnnotations;

namespace CartWise.Api.Validation;

/// <summary>Indian pincodes have 6 digits and never start with 0.</summary>
public class PincodeAttribute : RegularExpressionAttribute
{
    public PincodeAttribute() : base("^[1-9][0-9]{5}$")
    {
        ErrorMessage = "Pincode must be 6 digits and cannot start with 0.";
    }
}
