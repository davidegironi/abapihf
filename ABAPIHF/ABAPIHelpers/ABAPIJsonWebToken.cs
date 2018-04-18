#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;

namespace AB.API.HF
{
    public class ABAPIJsonWebToken : IABAPIToken
    {
        /// <summary>
        /// The secret key
        /// </summary>
        private readonly string _secret = null;

        /// <summary>
        /// Token issuer
        /// </summary>
        private readonly string _issuer = null;

        /// <summary>
        /// Token audience
        /// </summary>
        private readonly string _audience = null;

        /// <summary>
        /// Token expiration days
        /// </summary>
        private readonly Nullable<int> _expiresdays = null;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="secret"></param>
        /// <param name="issuer"></param>
        /// <param name="audience"></param>
        /// <param name="expiresdays"></param>
        public ABAPIJsonWebToken(string secret, string issuer, string audience, Nullable<int> expiresdays)
        {
            this._issuer = issuer;
            this._audience = audience;
            this._expiresdays = expiresdays;
            this._secret = secret;
        }

        /// <summary>
        /// Get a new token
        /// </summary>
        /// <param name="username"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public string GetToken(string username, string displayname, Nullable<DateTime> expires)
        {
            string ret = null;

            SigningCredentials signingCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_secret)), SecurityAlgorithms.HmacSha256);

            //set expires time
            Nullable<DateTime> expiress = (_expiresdays != null ? (Nullable<DateTime>)DateTime.UtcNow.AddDays((int)_expiresdays).AddSeconds(1) : null);
            if (expires != null)
                expiress = (DateTime)expires;
            else
                expiress = DateTime.UtcNow.AddYears(10);
            if (expiress != null)
            {
                if ((DateTime)expiress < DateTime.UtcNow)
                    expiress = DateTime.UtcNow.AddSeconds(1);
            }
            else
                expiress = DateTime.UtcNow.AddYears(10);

            //set identity
            ClaimsIdentity identity = new ClaimsIdentity(
                new[] {
                    new Claim(ClaimTypes.UserData, username),
                    new Claim("_username", username),
                    new Claim("_displayname", displayname),
                });

            //set token
            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            SecurityToken securityToken = handler.CreateToken(new SecurityTokenDescriptor()
            {
                Issuer = _issuer,
                Audience = _audience,
                SigningCredentials = signingCredentials,
                Subject = identity,
                Expires = expiress
            });
            ret = handler.WriteToken(securityToken);

            return ret;
        }

        /// <summary>
        /// Validate a token
        /// </summary>
        /// <param name="token"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        public bool ValidateToken(string token, ref string username)
        {
            bool ret = false;

            username = null;

            //set validation parameters
            TokenValidationParameters validationParameters = new TokenValidationParameters()
            {
                ValidIssuer = _issuer,
                ValidAudience = _audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_secret))
            };

            //validate the token
            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            try
            {
                SecurityToken securityToken;
                ClaimsPrincipal principal = handler.ValidateToken(token, validationParameters, out securityToken);
                Claim claim = principal.Claims.FirstOrDefault();
                if (claim != null)
                {
                    //check expiration
                    if (securityToken.ValidTo > DateTime.UtcNow)
                    {
                        if (!String.IsNullOrEmpty(claim.Value))
                        {
                            username = claim.Value;
                            ret = true;
                        }
                    }
                }
            }
            catch
            { }

            return ret;
        }

        /// <summary>
        /// Get a random string
        /// </summary>
        /// <param name="length"></param>
        /// <returns></returns>
        private string GetRandomString(int length)
        {
            string ret = "";

            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            char[] stringT = new char[length];
            Random random = new Random((int)System.DateTime.UtcNow.Ticks);
            for (int i = 0; i < stringT.Length; i++)
            {
                stringT[i] = chars[random.Next(chars.Length)];
            }
            ret = new String(stringT);

            return ret;
        }

    }
}
