/* ~/Services/ImageStore.cs: */

namespace LibraryManagementSystem.Services
{
    public interface IImageStore
    {
        // Bu metod xəta varsa xəta mesajını qaytarır, yoxdursa null qaytarır (fayl seçilməyibsə də null qaytarır):
        string? Validate(IFormFile? file); // IFormFile ASP.NET Core-da HTTP request ilə göndərilən (istifadəçinin upload etmək üçün seçdiyi) faylı təmsil edir. Metodun qaytaracağı dəyərin data tipi stringdir, ? işarəsi null qaytarıla biləcəyini də göstərir.

        // Bu metod faylı wwwroot/Uploads qovluğuna yazır və fayl adını qaytarır:
        Task<string> SaveAsync(IFormFile file); // Task<string> - metod işini bitirəndə string qaytaracaq deməkdir. Task sözü əməliyyatın hələ bitmədiyini, nəticənin gələcəkdə (əməliyyat bitəndə) hazır olacağını bildirir. Nəticəni gözləmək üçün await istifadə olunur.

        // Faylı diskdən silir (ad boşdursa və ya fayl yoxdursa heç nə etmir):
        void Delete(string? fileName);
    }

    public class ImageStore : IImageStore
    {
        // Yüklənməsinə icazə verilən fayl (şəkil) uzantıları (extensionlar):
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" }; // string[] - string-lərdən ibarət array deməkdir, içində nöqtə ilə yazılmış icazə verilən uzantılar var (Path.GetExtension() uzantını nöqtə ilə qaytarır). static sözü bu array-in hər object üçün ayrıca yaranmadığını, class üçün bir dənə olduğunu bildirir. private sözü arrayi yalnız bu class daxilində istifadə etməyə icazə verir. readonly sözü arrayə sonradan başqa array mənimsədilməsinin qarşısını alır.

        // Faylın formatını və tipini (faylın məzmun növünü, yəni MIME type-ını) yoxlamaq üçün array (şəkil üçün icazə verilən ContentTypelar):
        private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/png", "image/webp" };

        // Maksimum şəkil ölçüsü 5 MB:
        private const long MaxImageSize = 5 * 1024 * 1024; // Şəkil faylının ölçüsü maksimum 5 MB ola bilər (const - sabit dəyər). 5 * 1024 * 1024 = 5 242 880 bayt. long böyük int-dir (fayl ölçüsü bayt ilə ifadə olunduğu üçün data type olaraq long istifadə edilir).

        // Şəkillərin yazıldığı qovluğun tam yolu (məsələn, C:\...\wwwroot\Uploads). Bu yol aşağıdakı constructor-da bir dəfə hazırlanır və bütün metodlar ondan istifadə edir. readonly - sonradan dəyişdirilə bilməz deməkdir:
        private readonly string _folder;

        // Constructor: IWebHostEnvironment tətbiqin işlədiyi mühit haqqında məlumat verən interface-dir.
        public ImageStore(IWebHostEnvironment env)
        {
            _folder = Path.Combine(env.WebRootPath, "Uploads"); // env.WebRootPath wwwroot qovluğunun diskdəki tam yoludur. Şəkillər wwwroot-un içində saxlanılır, çünki brauzerə yalnız wwwroot-un içindəki fayllar birbaşa göstərilə bilir (~/Uploads/fayladı). Path.Combine yolları birləşdirir və \ və / işarələrini özü düzgün qoyur.
        }

        // Yüklənən faylın icazə verilən şəkil formatında olub-olmadığını, yəni şəklin düzgün olub-olmadığını yoxlayan metod:
        public string? Validate(IFormFile? file) // Bu metod ya null ya da error mesajı (string) qaytaracaq (metodun tipi stringdir, ? işarəsi null qaytara biləcəyini də göstərir).
        {
            // Fayl (şəkil) seçilməyibsə xəta yoxdur, validation lazım deyil:
            if (file is null || file.Length == 0)
            {
                return null; // Şəkil seçmək məcburi olmadığı üçün şəkil seçilmədikdə metod bu if blokuna düşür və null qaytarır.
            } // Bu if istifadəçi tərəfindən fayl seçilib-seçilmədiyini yoxlayır. file variable-ı nulldırsa və ya ölçüsü 0-dırsa bu if true olur və metod null qaytarır.

            // Fayl ölçüsü yoxlanılır:
            if (file.Length > MaxImageSize)
            {
                return "Şəklin ölçüsü maksimum 5 MB ola bilər!";
            } // Bu if faylın ölçüsünü yoxlayır, seçilmiş faylın ölçüsü 5 MB-dan (yəni MaxImageSize-ın dəyərindən) böyükdürsə metod bu if blokuna düşür, buradakı error mesajını qaytarır və dayanır. Çünki şəkil validationdan keçmədi, aşağıdakı sətirlər işə düşməməlidir. Metodun aşağıdakı sətirlərə keçməsi üçün bu if-in şərti false gəlməlidir.

            // Faylın extension-ı götürülür:
            string extension = Path.GetExtension(file.FileName).ToLowerInvariant(); // file.FileName faylın adını verir (FileName IFormFile-in property-sidir), Path.GetExtension() faylın adının yalnız extension hissəsini nöqtə ilə birlikdə götürür (məsələn, ".JPG"), ToLowerInvariant() onun bütün hərflərini kiçik hərflərə çevirir (".jpg"). Hərfləri kiçik etməkdə məqsəd böyük-kiçik yazılış fərqlərini aradan qaldırmaqdır.

            // Extension icazə verilən formatlar arasında deyilsə:
            if (!AllowedExtensions.Contains(extension)) // Bu if extension-ın AllowedExtensions arrayindəki dəyərlərdən biri ilə üst-üstə düşüb-düşmədiyini yoxlayır. Üst-üstə düşmürsə if true gəlir, metod error mesajı qaytarır və dayanır, çünki fayl validationdan keçmədi.
            {
                return "Yalnız JPG, JPEG, PNG və WEBP uzantılarına sahib şəkil yükləyə bilərsiniz!";
            }

            // ContentType yoxlanılır:
            string contentType = (file.ContentType ?? string.Empty).ToLowerInvariant(); // file.ContentType faylın məzmun növünü (MIME type-ını, məsələn, image/png) verir (ContentType IFormFile-in property-sidir), ToLowerInvariant() onu kiçik hərflərə çevirir. ?? string.Empty - brauzer Content-Type başlığını göndərməyibsə ContentType null ola bilər, bu halda boş mətn götürülür ki, ToLowerInvariant() NullReferenceException xətası verməsin.
            if (!AllowedContentTypes.Contains(contentType)) // contentType AllowedContentTypes arrayindəki dəyərlərdən biri ilə üst-üstə düşmürsə (fayl şəkil formatında deyilsə) if true gəlir, metod error mesajı qaytarır və dayanır.
            {
                return "Yüklənən fayl şəkil formatında deyil!";
            }
            // Həm extension, həm də format (MIME) yoxlanması səhvən başqa tip fayl yüklənməsinin qarşısını alır (faylın içini yoxlamır).

            // Fayl bütün validationlardan keçibsə (yuxarıdakı if blokları false gəlibsə) metod null qaytarır, yəni xəta yoxdur:
            return null;
        }

        // Şəkli diskə yazan metod:
        public async Task<string> SaveAsync(IFormFile file)
        {
            // Uploads qovluğu yoxdursa yaradılır, varsa heç nə etmir (xəta vermir):
            Directory.CreateDirectory(_folder);

            // Faylın yeni adı: Guid.NewGuid() unikal ad yaradır, sonuna orijinal extension (kiçik hərflə) əlavə olunur:
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName).ToLowerInvariant();

            // Faylın diskdəki tam yolu - Uploads qovluğu + yeni ad:
            string filePath = Path.Combine(_folder, fileName);

            // new FileStream(filePath, FileMode.CreateNew) filePath yolunda yeni boş fayl yaradır. FileMode.CreateNew - yalnız yeni fayl yaradır, həmin adda fayl artıq varsa xəta verir (yəni mövcud şəkli səhvən üstündən yazmır; Guid istifadə edildiyi üçün eyni adlı fayl yaranma ehtimalı demək olar ki yoxdur). await using - metodun sonunda stream avtomatik bağlanır (Dispose): bufferdəki məlumat diskə yazılır və fayl başqa proseslər üçün azad olur. Dispose faylı bağlayır, yaddaşı sonradan GC (Garbage Collector) təmizləyir:
            await using var stream = new FileStream(filePath, FileMode.CreateNew);

            // Yüklənən faylın məzmunu həmin açılmış fayla kopyalanır (yəni şəkil diskə yazılır):
            await file.CopyToAsync(stream); // CopyToAsync() IFormFile-in metodudur, istifadəçinin upload etdiyi faylın məzmununu verilən stream-ə kopyalayır. stream yuxarıda yaradılmış diskdəki fayla yazır, nəticədə şəklin özü fiziki fayl kimi Uploads qovluğunda (məsələn, E:\LMS\LibraryManagementSystem\wwwroot\Uploads) yaranır. DB-yə isə şəklin adı (ImagePath) controller-də yazılır.

            // Yalnız fayl adı qaytarılır (tam yol yox). Bu ad DBdə saxlanılır (məsələn, ImagePath), şəkil göstərilərkən ~/Uploads/ + ad şəklində istifadə olunur:
            return fileName;
        }

        // Şəkli diskdən silən metod (məsələn, şəkil əvəz olunanda və ya kitab/müəllif silinəndə köhnə fayl diskdə qalmasın deyə):
        public void Delete(string? fileName)
        {
            // Ad yoxdursa (null, boş və ya yalnız boşluqdursa) silinəcək fayl yoxdur, metod dayanır. Şəkli olmayan kitab silinəndə xəta çıxmır:
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            // Path.GetFileName yalnız fayl adını saxlayır:
            string filePath = Path.Combine(_folder, Path.GetFileName(fileName));

            // Fayl diskdə həqiqətən varsa silinir. Yoxdursa File.Delete-ə ehtiyac yoxdur, proqram xəta vermir:
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
