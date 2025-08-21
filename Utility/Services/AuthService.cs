using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using DataAccess.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Models.Configurations;
using Models.DTOs.AccountDTOs;
using Models.Entities;
using Utility.Services.IService;
using static Models.Enums.Roles;
namespace Utility.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly EgyptTripDbContext _context;
        private readonly JWT _jwt;
        private readonly IMapper _mapper;


        public AuthService(
                   UserManager<ApplicationUser> userManager,
                   RoleManager<ApplicationRole> roleManager,
                   EgyptTripDbContext context,
                   IOptions<JWT> jwt, IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _jwt = jwt.Value;
            _mapper = mapper;
        }

        private async Task<string> GenerateJwtToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);
            var roleClaims = new List<Claim>();
            
            foreach (var role in roles)
                roleClaims.Add(new Claim("roles", role));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Role, roles.FirstOrDefault() ?? string.Empty),
            }
            .Union(userClaims)
            .Union(roleClaims);


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(_jwt.DurationInDays),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<AuthResponse> RegisterTouristAsync(RegisterTouristDto model)
        {
            var user = _mapper.Map<ApplicationUser>(model);
            var exist = await _userManager.FindByEmailAsync(model.Email);
            //check if user already exists
            if (exist != null)
                return new AuthResponse(false, message: "Email or Password is Wrong");
            
            user.IsVerified = true; //make the tourist by default is verified
            
            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return new AuthResponse(false, errors: result.Errors.Select(e => e.Description).ToArray());
           

            await _userManager.AddToRoleAsync(user, Role.Tourist.ToString());
            var token = await GenerateJwtToken(user);
            return new AuthResponse(true, token: token, message: "Tourist registered successfully");
        }
      
        public async Task<AuthResponse> RegisterTourGuideAsync(RegisterTourGuideDto model)
        {
            var user = _mapper.Map<ApplicationUser>(model);
            var exist = await _userManager.FindByEmailAsync(model.Email);
            //check if user already exists
            if (exist != null)
                return new AuthResponse(false, message: "Email or Password is Wrong");

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return new AuthResponse(false, errors: result.Errors.Select(e => e.Description).ToArray());

            var tourGuide = _mapper.Map<TourGuide>(model);
            tourGuide.UserID = user.Id; // Set after user creation
            _context.TourGuides.Add(tourGuide);
            await _context.SaveChangesAsync();
            await _userManager.AddToRoleAsync(user, Role.TourGuide.ToString());
            var token = await GenerateJwtToken(user);
            return new AuthResponse(true, token: token, message: "TourGuide registered successfully");
        }
        

        public async Task<AuthResponse> RegisterHotelAsync(RegisterHotelDto model)
        {
            var user = _mapper.Map<ApplicationUser>(model);
            
            //check if user already exists
            var exist = await _userManager.FindByEmailAsync(model.Email);
            if (exist != null)
                return new AuthResponse(false, message: "Email or Password is Wrong");

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return new AuthResponse(false, errors: result.Errors.Select(e => e.Description).ToArray());

            var hotel = _mapper.Map<Hotel>(model);
            hotel.UserID = user.Id; // Set after user creation
            _context.Hotels.Add(hotel);
            await _context.SaveChangesAsync();
            await _userManager.AddToRoleAsync(user, Role.Hotel.ToString());
            var token = await GenerateJwtToken(user);
            return new AuthResponse(true, token: token, message: "Hotel registered successfully");
        }
        
        public async Task<AuthResponse> RegisterTourismCompanyAsync(RegisterTourismCompanyDto model)
        {
            var user = _mapper.Map<ApplicationUser>(model);
            //check if user already exists
            var exist = await _userManager.FindByEmailAsync(model.Email);
            if (exist != null)
                return new AuthResponse(false, message: "Email or Password is Wrong");

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return new AuthResponse(false, errors: result.Errors.Select(e => e.Description).ToArray());

            var company = _mapper.Map<TourismCompany>(model);
            company.UserID = user.Id; // Set after user creation
            _context.TourismCompanies.Add(company);
            await _context.SaveChangesAsync();
            await _userManager.AddToRoleAsync(user, Role.TourismCompany.ToString());
            var token = await GenerateJwtToken(user);
            return new AuthResponse(true, token: token, message: "TourismCompany registered successfully");
        }
        
        public async Task<AuthResponse> RegisterAdminAsync(RegisterAdminDto model)
        {
            var user = _mapper.Map<ApplicationUser>(model);
            //check if user already exists
            var exist = await _userManager.FindByEmailAsync(model.Email);
            if (exist != null)
                return new AuthResponse(false, message: "Email or Password is Wrong");
            
            user.IsVerified = true;//making the admin regiter status is verified
            
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return new AuthResponse(false, errors: result.Errors.Select(e => e.Description).ToArray());

            await _userManager.AddToRoleAsync(user, Role.Admin.ToString());
            var token = await GenerateJwtToken(user);
            return new AuthResponse(true, token: token, message: "Admin registered successfully");
        }
       

        public async Task<AuthResponse> LoginAsync(LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
                return new AuthResponse(false, message: "Invalid email or password");

            var token = await GenerateJwtToken(user);
            return new AuthResponse(true, token: token, message: "Login successful");
        }

        // Add this method to your AuthService class

        public async Task<string> GenerateTokenForUser(ApplicationUser user)
        {
            return await GenerateJwtToken(user);
        }
    }
}