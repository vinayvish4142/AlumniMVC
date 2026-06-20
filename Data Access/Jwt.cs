using DPSAlumniMVC.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DPSAlumniMVC.Data_Access
{
    public class Jwt
    {
        public string Key { get; set; }
        public string Duration { get; set; }

        public Jwt(string Key, string Duration) 
        { 
            this.Key = Key??"";
            this.Duration = Duration??"";
        }

        public string GenerateToken(User user)
        {
            var key =new SymmetricSecurityKey(Encoding.UTF8.GetBytes(this.Key));
            var credentials= new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim("id",user.id.ToString()),
                new Claim("UserName",user.UserName),
                new Claim("Name",user.Name),
                new Claim("Phone",user.Phone),
                new Claim("Email",user.Email),
                new Claim("Password",user.Password),
                new Claim("Active",user.Active.ToString()),
                new Claim("Blocked",user.Blocked.ToString()),
                new Claim("CreatedDate",user.CreatedDate),
                new Claim("UserType",user.UserType.ToString()),

            };
            var jwtToken = new JwtSecurityToken(
                issuer: "",
                audience: "",
                claims: claims,
                expires: DateTime.Now.AddMinutes(Int32.Parse(this.Duration)),
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(jwtToken);
        }
    }
}
