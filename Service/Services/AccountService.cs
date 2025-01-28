using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Account;
using Service.Helpers.DTOs.Product;
using Service.Helpers.Enums;
using Service.Helpers.Responses;
using Service.Services.Interfaces;
using System.Data;
using System.Diagnostics.Metrics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static System.Net.WebRequestMethods;

namespace Service.Services
{
	public class AccountService : IAccountService
	{
		private readonly UserManager<AppUser> _userManager;
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly IUserCartRepository _userCartRepository;
		private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
		private readonly IConfiguration _configuration;
		private readonly IEmailService _emailService;

		public AccountService(UserManager<AppUser> userManager,
							  RoleManager<IdentityRole> roleManager,
							  IMapper mapper,
							  IConfiguration configuration,
							  IEmailService emailService,
							  IUserCartRepository userCartRepository,
							  IOrderRepository orderRepository)
		{
			_mapper = mapper;
			_userManager = userManager;
			_roleManager = roleManager;
			_configuration = configuration;
			_emailService = emailService;
			_userCartRepository = userCartRepository;
			_orderRepository = orderRepository;
		}


		public async Task<EmailConfirmationResponse> SendEmail(string email, string subject)
		{
			var user = await _userManager.FindByEmailAsync(email);

			string token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
			string encodedToken = Uri.EscapeDataString(token);

			string html = string.Empty;

			string url = $"https://localhost:7058/api/ui/Account/EmailConfirm?userId={user.Id}&token={encodedToken}";

			using (StreamReader reader = new("C:\\Users\\Valeh\\Desktop\\CODE PB102\\AllaiaApp\\Service\\Helpers\\EmailTemplates\\EmailConfirm.html"))
			{
				html = reader.ReadToEnd();
			}
			html = html.Replace("{{confirmlink}}", url).Replace("{##username##}", user.UserName);

			_emailService.Send(user.Email, "Register Confirmation", html);
			return new EmailConfirmationResponse()
			{
				Success = false,
				Messages = new List<string> { "Please check email Address" }
			};
		}
        public async Task SendInvoiceEmail
            (
            string invoiceNo,
            DateTime CreatedDate,
            AppUser user,
            IEnumerable<OrderDetails> orderDetails
            )
        {
            string html = string.Empty;

            using (StreamReader reader = new("C:\\Users\\Valeh\\Desktop\\CODE PB102\\AllaiaApp\\Service\\Helpers\\EmailTemplates\\allaia-order-create-email.html"))
            {
                html = reader.ReadToEnd();
            }
           
			string tableTr = string.Empty;
			foreach(var orderDetail in orderDetails)
			{
			tableTr	+= $"<tr>" +
					$"\r\n\r\n\t\t\t\t" +
					$"<td>{orderDetail.Product.SKU}</td>\r\n\r\n\t\t\t\t" +
					$"<td>{orderDetail.Product.Name}</td>\r\n\r\n\t\t\t\t" +
					$"<td>${orderDetail.Price}</td>\r\n\r\n\t\t\t\t" +
					$"<td>{orderDetail.Discount} %</td>\r\n\r\n\t\t\t\t" +
					$"<td>{orderDetail.Count} X</td>\r\n\r\n\t\t\t\t" +
					$"<td>${orderDetail.Total}</td>\r\n\t\t\t</tr>";
			}
			html = html.Replace("{{invoiceNo}}", invoiceNo)
			   .Replace("{{createdDate}}", CreatedDate.ToString())
			   .Replace("{{City}}", user.City)
			   .Replace("{{PostalCode}}", user.PostalCode)
			   .Replace("{{PhoneNumber}}", user.PhoneNumber)
			   .Replace("{{Username}}", user.UserName)
			   .Replace("{{Email}}", user.Email)
			   .Replace("{{Full Name}}", user.FullName)
			   .Replace("{{tableTr}}", tableTr)
			   .Replace("{{end_SubTotal}}", orderDetails.Sum(x => x.Price * x.Count).ToString())
			   .Replace("{{end_Total}}", orderDetails.Sum(x => (x.Price - (x.Price * x.Discount / 100)) * x.Count).ToString())
               ;
            _emailService.Send(user.Email, $"{invoiceNo} Order Created", html);
        }
        public async Task SendChangeOrderStatusEmail
            (
            string invoiceNo,
			string status,
            DateTime CreatedDate,
            AppUser user,
            IEnumerable<OrderDetails> orderDetails
            )
        {
            string html = string.Empty;

            using (StreamReader reader = new("C:\\Users\\Valeh\\Desktop\\CODE PB102\\AllaiaApp\\Service\\Helpers\\EmailTemplates\\allaia-order-create-email.html"))
            {
                html = reader.ReadToEnd();
            }

            string tableTr = string.Empty;
            foreach (var orderDetail in orderDetails)
            {
                tableTr += $"<tr>" +
                        $"\r\n\r\n\t\t\t\t" +
                        $"<td>{orderDetail.Product.SKU}</td>\r\n\r\n\t\t\t\t" +
                        $"<td>{orderDetail.Product.Name}</td>\r\n\r\n\t\t\t\t" +
                        $"<td>${orderDetail.Price}</td>\r\n\r\n\t\t\t\t" +
                        $"<td>{orderDetail.Discount} %</td>\r\n\r\n\t\t\t\t" +
                        $"<td>{orderDetail.Count} X</td>\r\n\r\n\t\t\t\t" +
                        $"<td>${orderDetail.Total}</td>\r\n\t\t\t</tr>";
            }
            html = html.Replace("{{invoiceNo}}", invoiceNo)
               .Replace("{{createdDate}}", CreatedDate.ToString())
               .Replace("{{City}}", user.City)
               .Replace("{{PostalCode}}", user.PostalCode)
               .Replace("{{PhoneNumber}}", user.PhoneNumber)
               .Replace("{{Username}}", user.UserName)
               .Replace("{{Email}}", user.Email)
               .Replace("{{Full Name}}", user.FullName)
               .Replace("{{tableTr}}", tableTr)
               .Replace("{{end_SubTotal}}", orderDetails.Sum(x => x.Price * x.Count).ToString())
               .Replace("{{end_Total}}", orderDetails.Sum(x => (x.Price - (x.Price * x.Discount / 100)) * x.Count).ToString())
               ;
            _emailService.Send(user.Email, $"{invoiceNo} Order Status Changed to {status}", html);
        }

        public async Task<EmailConfirmationResponse> EmailConfirm(string userId, string token)
		{
			var user = await _userManager.FindByIdAsync(userId) ?? throw new NotFoundException(ExceptionMessages.NotFoundMessage);
			string decodedToken = Uri.UnescapeDataString(token);
			var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

			if (!result.Succeeded)
			{
				return new EmailConfirmationResponse()
				{
					Success = true,
					Messages = new List<string> { "Email Confirmation Failed" }
				};
			}

			return new EmailConfirmationResponse()
			{
				Success = false,
				Messages = new List<string> { "Email Confirmation Success" }
			};
		}



		public async Task<bool> AddRoleAsync(string userId, string roleId)
		{
			var user = await _userManager.FindByIdAsync(userId);
			if (user is null) throw new NotFoundException("User Not found");

			var role = await _roleManager.FindByIdAsync(roleId);
			if (user is null) throw new NotFoundException("Role Not Found");

			var hasRole = await _userManager.IsInRoleAsync(user, role.Name);

			if (hasRole)
			{
				return false;
			}
			await _userManager.AddToRoleAsync(user, role.Name);

			return true;
		}
		

		public async Task<SignUpResponse> SignUpAsync(SignUpDto user)
		{
			var appUser = _mapper.Map<AppUser>(user);
			var result = await _userManager.CreateAsync(appUser,user.Password);
			if (!result.Succeeded)
			{
				return new SignUpResponse { Success = false, Messages = result.Errors.Select(x => x.Description) };
			}
			await _userManager.AddToRoleAsync(appUser, Roles.Member.ToString());
			await SendEmail(user.Email, "Email Confirmation");
			
			return new SignUpResponse { Success = true,Messages = new List<string>(){"Register Success"} };
		}

		public async Task<SignInResponse> SignInAsync(SignInDto user)
		{
			var findUser = await _userManager.FindByNameAsync(user.UsernameOrEmail);
			if (findUser == null)
			{
				findUser = await _userManager.FindByEmailAsync(user.UsernameOrEmail);
				if (findUser == null)
				{
					return new SignInResponse {
						Success = false,
						Messages = new List<string>() { "Login Failed" },
						Token = null 
					};
				}
			}
			
			var result = await _userManager.CheckPasswordAsync(findUser, user.Password);
			var isConfirmEmail = await _userManager.IsEmailConfirmedAsync(findUser);

			if (!result)
			{
				return new SignInResponse
				{
					Success = false,
					Messages = new List<string>() { "Login Failed" },
					Token = null
				};
			}
			if (!isConfirmEmail)
			{
				return new SignInResponse
				{
					Success = false,
					Messages = new List<string>() { "Please verify your email address first." },
					Token = null
				};
			}
			List<string> roles = new List<string>();
			var findUserRoles = await _userManager.GetRolesAsync(findUser);
			foreach (var role in findUserRoles)
			{
				roles.Add(role.ToString());
			}

			var token = GenerateJwtToken(findUser.Id,
				user.UsernameOrEmail,
				roles,findUser.PostalCode,
				findUser.PhoneNumber,
				findUser.UserName,
				findUser.FullName);

			return new SignInResponse
			{
				Success = true,
				Messages = new List<string>() { "Successfully Login" },
				Token = token
			};

		}


		private string GenerateJwtToken(string Id,string usernameOrEmail, List<string> roles,string postalCode,string phoneNumber,string username,string fullName)
		{
			var claims = new List<Claim>
		{
			new Claim(JwtRegisteredClaimNames.Sub, usernameOrEmail),
			new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
			new Claim(ClaimTypes.NameIdentifier, usernameOrEmail),
			new Claim(ClaimTypes.PostalCode,postalCode),
			new Claim("id",Id),
			new Claim("phoneNumber",phoneNumber),
			new Claim("username",username),
			new Claim("fullName",fullName),
		};

			roles.ForEach(role =>
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
			});

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtKey"]));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
			var expires = DateTime.Now.AddDays(Convert.ToDouble(_configuration["JwtExpireDays"]));

			var token = new JwtSecurityToken(
				_configuration["JwtIssuer"],
				_configuration["JwtIssuer"],
				claims,
				expires: expires,
				signingCredentials: creds
			);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}

		public async Task<bool> CreateRolesAsync()
		{
			foreach (var role in Enum.GetValues(typeof(Roles)))
			{
				await _roleManager.CreateAsync(new IdentityRole
				{
					Name = role.ToString()
				});
			}
			return true;
		}

		public async Task<DataOperationResponse> AddToCartAsync(AddCartDto addCart)
		{
			var findData = await _userCartRepository.GetUserCart(addCart.AppUserId,addCart.ProductId);
			if (findData != null)
			{
				addCart.Count = findData.Count + 1;
				_mapper.Map(addCart, findData);
				await _userCartRepository.EditAsync(findData);
				return new DataOperationResponse
				{
					Success = true,
					Message = "Product successfully added to cart"
				};
			}
			await _userCartRepository.CreateAsync(_mapper.Map<UserCart>(addCart));
			return new DataOperationResponse
			{
				Success = true,
				Message = "Product successfully added to cart"
			};
		}

		public async Task<double> GetCartTotal(string userId)
		{
			return await _userCartRepository.GetCartTotal(userId);
		}

		public async Task<IEnumerable<ProductDto>> GetProducts(string userId)
		{
			return _mapper.Map<IEnumerable<ProductDto>>(await _userCartRepository.GetProducts(userId));
		}

		public async Task<int> GetProductCountByUserIdAsync(string userId, int productId)
		{
			return await _userCartRepository.GetProductCountByUserIdAsync(userId, productId);
		}

		public async Task UpdateCartAsync(string userId, int productId, int count)
		{
			await _userCartRepository.UpdateCartAsync(userId, productId, count);
		}

		public async Task DeleteCartAsync(string userId, int productId)
		{
			await _userCartRepository.DeleteCartAsync(userId, productId);
		}
        
        public async Task CompleteCartAsync(string userId)
        {
            var order = await _userCartRepository.CompleteCartAsync(userId);
			var findUser = await _userManager.FindByIdAsync(userId);
			await SendInvoiceEmail(order.OrderNo, order.CreatedDate, findUser, order.OrderDetails);
        }

        public async Task<IEnumerable<OrderDto>> GetAllOrdersByUserIdAsync(string userId)
        {
            return _mapper.Map<IEnumerable<OrderDto>>(await _orderRepository.GetAllOrdersByUserIdAsync(userId));
        }

		public async Task<IEnumerable<OrderDetailDto>> GetOrderDetailsByOrderIdAsync(int OrderId)
		{
			return _mapper.Map<IEnumerable<OrderDetailDto>>(await _orderRepository.GetOrderDetailsByOrderIdAsync(OrderId));
		}

		public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
		{
			return _mapper.Map<IEnumerable<OrderDto>>(await _orderRepository.GetAllOrdersAsync());
		}

        public async Task ChangeOrderStatusAsync(int orderId, string status)
        {
            var order = await _orderRepository.ChangeOrderStatusAsync(orderId, status);
			await SendChangeOrderStatusEmail(order.OrderNo,order.Status,order.CreatedDate,order.AppUser,order.OrderDetails);
        }
    }
}
 