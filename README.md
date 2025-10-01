
# Proje Detayı
Bu proje, bir araç kiralama firmasının araçlarının aktif çalışma, bakım ve boşta bekleme sürelerini izlemek ve bu verileri grafiklerle görselleştirmek için geliştirilmiş .NET MVC tabanlı bir web uygulamasıdır. 

## Kullanılan Teknolojiler

- ASP.NET Core 8 MVC
- SQL 
- ADO.NET
- Çok Katmanlı Mimari
- HTML, Bootsrap
- Chart.js

# Proje Mimarisi 
Proje, Repository ve Service yapıları kullanılarak oluşturulmuştur. Basitlik ve görevin kapsamı açısından DTO kullanılmamıştır. Görev tanımının gerektirdiği görselleştirme özelliği için istemci tarafında yaygın olarak kullanılan hafif ve güçlü bir JavaScript kütüphanesi olan Chart.js entegre edilmiştir. Bu sayede, İş Katmanında hesaplanan yüzdelik boşta bekleme ve aktif çalışma süreleri dinamik olarak görselleştirilmiştir.

## Veri Erişim Katmanı
ADO.NET Kullanımı:
Veri tabanı işlemleri için ADO.NET kullanılmıştır. CarRepository ve UserRepository sınıfları, doğrudan SqlConnection ve SqlCommand nesneleri ile SQL Server veritabanı ile iletişim kurar.
Interface: 
ICarRepository ve IUserRepository gibi interfaceler tanımlanarak veri erişim mantığı soyutlanmıştır.

## İş Katmanı
İş mantığı, CarService ve UserService sınıflarında toplanmıştır. Bu sınıflar, DAL katmanındaki Repository arayüzlerini kullanır.
Update metodunda, araçların boşta bekleme süresi (7x24) - (Aktif Çalışma Süresi + Bekım Süresi) formülü kullanılarak hesaplanır.

#  Rol Tabanlı Yetkilendirme
Projede, standart ASP.NET Core Identity sistemi yerine, basit ve görev odaklı bir Custom Yetkilendirme Mekanizması kullanılmıştır.

## Giriş İşlemi
LoginController, kullanıcı adı ve şifreyi doğrulamak için IUserService'i kullanır. Başarılı giriş sonrası Kullanıcı Rolü (Admin veya User) Session'a kaydedilir.
RoleAuthorizeAttribute: ACDTask.Extensions altındaki bu özel ActionFilterAttribute, bir Controller Action'ına erişimden önce Session'daki rolün gerekli rolle eşleşip eşleşmediğini kontrol eder.
Rol eşleşmezse, kullanıcı Login sayfasına yönlendirilir.
