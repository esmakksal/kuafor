using KuaforSistemi.Core.DTOs;

namespace KuaforSistemi.Web.Models;

// DTO aliases for missing types
public class UserDto : UserInfoDto { }
public class KuaforDto : UserInfoDto { }
public class SalonDto : IsletmeDto { }
public class SepetItemDto : MusteriSepetiDto { }
public class SepetEkleDto : SepeteEkleDto { }
public class OdemeDto : OdemeIslemDto { }
