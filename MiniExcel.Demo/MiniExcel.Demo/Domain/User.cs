using MiniExcelLib.Core.Attributes;

namespace MiniExcel.Demo.Domain;

/// <summary>
/// 用户信息
/// </summary>
public class User
{
    /// <summary>
    /// 用户姓名
    /// </summary>
    [MiniExcelColumn(Name = "姓名")]
    public string Name { get; set; }

    /// <summary>
    /// 电子邮箱
    /// </summary>
    [MiniExcelColumn(Name = "邮箱")]
    public string Email { get; set; }

    /// <summary>
    /// 手机号码
    /// </summary>
    [MiniExcelColumn(Name = "手机号码")]
    public string Mobile { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    [MiniExcelColumn(Name = "地址")]
    public string Address { get; set; }
}