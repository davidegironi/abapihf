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
        /// Token expiration
        /// </summary>
        private readonly DateTime _expires = DateTime.Now.AddDays(30);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="secret"></param>
        /// <param name="issuer"></param>
        /// <param name="audience"></param>
        /// <param name="expires"></param>
        public ABAPIJsonWebToken(string secret, string issuer, string audience, int expires)
        {
            this._issuer = issuer;
            this._audience = audience;
            this._expires = DateTime.Now.AddDays(expires);
            this._secret = secret;
        }

        /// <summary>
        /// Get a new token
        /// </summary>
        /// <param name="username"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public string GetToken(string username, Nullable<DateTime> expires)
        {
            string ret = null;

            SigningCredentials signingCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_secret)), SecurityAlgorithms.HmacSha256);

            //set expires time
            DateTime expiress = _expires;
            if (expires != null)
                expiress = (DateTime)expires;

            //set identity
            ClaimsIdentity identity = new ClaimsIdentity(
                new[] {
                    new Claim(ClaimTypes.UserData, username)
                });

            //set token
            JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
            SecurityToken securityToken = handler.CreateToken(new SecurityTokenDescriptor()
            {
                Issuer = _issuer,
                Audience = _audience,
                SigningCredentials = signingCredentials,
                Expires = _expires,
                Subject = identity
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
                    if (!String.IsNullOrEmpty(claim.Value))
                    {
                        username = claim.Value;
                        ret = true;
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
            Random random = new Random((int)System.DateTime.Now.Ticks);
            for (int i = 0; i < stringT.Length; i++)
            {
                stringT[i] = chars[random.Next(chars.Length)];
            }
            ret = new String(stringT);

            return ret;
        }

    }
}
