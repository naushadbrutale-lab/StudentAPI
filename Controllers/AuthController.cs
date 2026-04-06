using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var key = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes("THIS_IS_MY_SUPER_SECRET_KEY_12345678901234567890"));

var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

var token = new JwtSecurityToken(
    expires: DateTime.Now.AddHours(1),
    signingCredentials: creds
);

return Ok(new
{
    token = new JwtSecurityTokenHandler().WriteToken(token)
});