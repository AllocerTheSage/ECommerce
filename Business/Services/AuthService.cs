using AutoMapper;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utils.Responses;

namespace Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<Customer> userManager;
        private readonly SignInManager<Customer> signInManager;
        private readonly IMapper mapper;


        public AuthService(UserManager<Customer> userManager, SignInManager<Customer> signInManager, IMapper mapper)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mapper = mapper;
        }

        public async Task<IResult> LoginAsync(LoginDto model)
        {
            var result = await signInManager.PasswordSignInAsync(model.Username, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                return Result.Success();
            }
            else if (result.IsLockedOut)
            {
                return Result.Failure("Hesabınız güvenlik nedeniyle kilitlenmiştir. Lütfen daha sonra tekrar deneyiniz", 403);
            }
            else if (result.IsNotAllowed)
            {
                return Result.Failure("Bu hesapla giriş yapmaya izin verilmemiştir. Hesabınızı doğrulayın.", 403);
            }
            else if (result.RequiresTwoFactor)
            {
                return Result.Failure("İki faktörlü doğrulama gereklidir", 400);
            }
            else
            {
                return Result.Failure("Kullanıcı adı veya şifre yanlış!", 401);
            }
        }

        public async Task LogoutAsync()
        {
            await signInManager.SignOutAsync();
        }

        public async Task<IResult> RegisterAsync(RegisterDto model)
        {
            var customer = mapper.Map<Customer>(model);

            // Yeni müşteriyi veritabanına kaydeder ve şifresi ile birlikte oluşturur
            var result = await userManager.CreateAsync(customer, model.Password);

            // Kayıt işlemi başarılı ise başarı mesajı döndürür
            if (result.Succeeded)
            {
                return Result.Success();
            }
            else
            {
                // Kayıt işlemi başarısız ise hata mesajlarını döndürür
                return Result.Failure(result.Errors.Select(x => x.Description));
            }
        }
    }

}
