using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using DrShabanpourClinic.Core.Enum;
using DrShabanpourClinic.Models.PublicModel;

namespace DrShabanpourClinic.Core.Class
{
    public class ClsToast
    {
        public const string TempDataKey = "AorcToastMessages";

        public void AddMessage(ITempDataDictionary tempData, string message, ToastType type = ToastType.Success, string? title = null)
        {
            var list = new List<ToastMessagePublicModel>();
            if (tempData.TryGetValue(TempDataKey, out var existing) && existing is string json && !string.IsNullOrEmpty(json))
            {
                try
                {
                    list = JsonSerializer.Deserialize<List<ToastMessagePublicModel>>(json) ?? new();
                }
                catch
                {
                    list = new();
                }
            }

            list.Add(new ToastMessagePublicModel
            {
                Title = title ?? type switch
                {
                    ToastType.Success => "موفق",
                    ToastType.Error => "خطا",
                    ToastType.Warning => "هشدار",
                    _ => "اطلاع"
                },
                Message = message,
                Type = type.ToString().ToLowerInvariant()
            });

            tempData[TempDataKey] = JsonSerializer.Serialize(list);
        }

        public void AddDbResult(ITempDataDictionary tempData, SaveChangesResult.Result result, string? successMessage = null)
        {
            switch (result)
            {
                case SaveChangesResult.Result.Save:
                    AddMessage(tempData, successMessage ?? "تغییرات با موفقیت ذخیره شد.", ToastType.Success);
                    break;
                case SaveChangesResult.Result.Duplicate:
                    AddMessage(tempData, "این مقدار قبلاً ثبت شده است (تکراری).", ToastType.Warning);
                    break;
                case SaveChangesResult.Result.NotFound:
                    AddMessage(tempData, "رکورد مورد نظر یافت نشد.", ToastType.Error);
                    break;
                case SaveChangesResult.Result.Error_IsNull:
                    AddMessage(tempData, "اطلاعات ارسالی ناقص است.", ToastType.Error);
                    break;
                default:
                    AddMessage(tempData, "خطا در ذخیره‌سازی اطلاعات. لطفاً دوباره تلاش کنید.", ToastType.Error);
                    break;
            }
        }
    }
}
