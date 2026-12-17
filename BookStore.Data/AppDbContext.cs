using System;
using BookStore.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data
{
    /// <summary>
    /// Контекст базы данных терминала книжного магазина.
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Инициализирует контекст базы данных с заданными параметрами.
        /// </summary>
        /// <param name="options">Параметры конфигурации DbContext.</param>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Unit> Units => Set<Unit>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Администратор" },
                new Role { RoleId = 2, RoleName = "Менеджер" },
                new Role { RoleId = 3, RoleName = "Авторизированный клиент" }
            );

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, FullName = "Никифорова Анна Семеновна", Login = "94d5ous@gmail.com", Password = "uwU7458A", RoleId = 1 },
                new User { UserId = 2, FullName = "Стелина Евгения Петровна", Login = "uth4iz@mail.com", Password = "s2L6KZG", RoleId = 1 },
                new User { UserId = 3, FullName = "Михайлюк Анна Вячеславовна", Login = "5d4zbu@tutanota.com", Password = "rwVDh9", RoleId = 1 },
                new User { UserId = 4, FullName = "Ситдикова Елена Анатольевна", Login = "ptec8ym@yahoo.com", Password = "LdNyos", RoleId = 2 },
                new User { UserId = 5, FullName = "Ворсин Петр Евгеньевич", Login = "1qz4kw@mail.com", Password = "gynQMT", RoleId = 2 },
                new User { UserId = 6, FullName = "Старикова Елена Павловна", Login = "4np6se@mail.com", Password = "AtnDjr", RoleId = 2 },
                new User { UserId = 7, FullName = "Никифорова Весения Николаевна", Login = "yzls62@outlook.com", Password = "JlFRCZ", RoleId = 3 },
                new User { UserId = 8, FullName = "Сазонов Руслан Германович", Login = "1diph5e@tutanota.com", Password = "8ntwUp", RoleId = 3 },
                new User { UserId = 9, FullName = "Одинцов Серафим Артёмович", Login = "tjde7c@yahoo.com", Password = "YOyhfR", RoleId = 3 },
                new User { UserId = 10, FullName = "Степанов Михаил Артёмович", Login = "wpmrc3do@tutanota.com", Password = "RSbvHv", RoleId = 3 }
            );

            modelBuilder.Entity<Unit>().HasData(new Unit { UnitId = 1, Name = "шт." });

            modelBuilder.Entity<Manufacturer>().HasData(
                new Manufacturer { ManufacturerId = 1, Name = "Яуза" },
                new Manufacturer { ManufacturerId = 2, Name = "Т8 Издательские технологии" },
                new Manufacturer { ManufacturerId = 3, Name = "Прогресс книга" },
                new Manufacturer { ManufacturerId = 4, Name = "Время" },
                new Manufacturer { ManufacturerId = 5, Name = "Лениздат" },
                new Manufacturer { ManufacturerId = 6, Name = "Неолит" },
                new Manufacturer { ManufacturerId = 7, Name = "Амрита-Русь" },
                new Manufacturer { ManufacturerId = 8, Name = "Златоуст" },
                new Manufacturer { ManufacturerId = 9, Name = "Аспект Пресс" },
                new Manufacturer { ManufacturerId = 10, Name = "ВКН" }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Художественная литература" },
                new Category { CategoryId = 2, Name = "Учебник для вузов" },
                new Category { CategoryId = 3, Name = "Хрестоматия" },
                new Category { CategoryId = 4, Name = "Учебное пособие" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Article = "А112Т4", Title = "Прокляты и убиты", UnitId = 1, Price = 585, Author = "Виктор Астафьев", ManufacturerId = 1, CategoryId = 1, Discount = 0, StockQuantity = 6, Description = "Роман-эпопею \"Прокляты и убиты\" Виктора Астафьева по праву считают одним из самых сильных и пронзительных произведений отечественной военной прозы.", Photo = "1.jpg" },
                new Product { Article = "G843H5", Title = "Тайны и загадки отца БраунаТайны и загадки отца Брауна", UnitId = 1, Price = 193, Author = "Гилберт Кит Честертон", ManufacturerId = 1, CategoryId = 1, Discount = 0, StockQuantity = 9, Description = "Гилберт Кит Честертон — признанный классик английской литературы, один из самых ярких писателей первой половины XX века. Классикой стали его романы и многочисленные эссе, однако любовь массового читателя принесли ему рассказы об отце Брауне, тихом, застенчивом священнике, мастерски раскрывающем наиболее запутанные загадки и преступления.", Photo = "2.jpg" },
                new Product { Article = "D325D4", Title = "Девайс", UnitId = 1, Price = 1599, Author = "Кирилл Каланджи", ManufacturerId = 2, CategoryId = 1, Discount = 5, StockQuantity = 12, Description = "Молодой фрилансер Захар Скаро устраивается на очередную подработку. Задача, казалось бы, тривиальная: тестирование нового устройства. Вот только вопрос в том, тестированием какой реальности занимается этот новый Девайс?", Photo = "3.jpg" },
                new Product { Article = "S432T5", Title = "Необыкновенное обыкновенное чудо. Школьные истории", UnitId = 1, Price = 549, Author = "Людмила Улицкая", ManufacturerId = 2, CategoryId = 1, Discount = 15, StockQuantity = 15, Description = null, Photo = "4.jpg" },
                new Product { Article = "F325D4", Title = "Чук и Гек", UnitId = 1, Price = 209, Author = "Аркадий Гайдар", ManufacturerId = 2, CategoryId = 1, Discount = 18, StockQuantity = 3, Description = "В книгу вошли повести и рассказы Аркадия Петровича Гайдара: \"Чук и Гек\", \"Горячий камень\" и \"Сказка о военной тайне, о Мальчише-Кибальчише и его твердом слове\"", Photo = "5.jpg" },
                new Product { Article = "G432G6", Title = "Информационная безопасность. Национальные стандарты Российской Федерации. 3-е издание. Учебное пособие", UnitId = 1, Price = 3899, Author = "Юрий Родичев", ManufacturerId = 3, CategoryId = 2, Discount = 22, StockQuantity = 3, Description = "В учебном пособии рассмотрено более 300 действующих открытых документов национальной системы стандартизации Российской Федерации, включая международные и межгосударственные стандарты в области информационной безопасности по состоянию на начало 2023 года.", Photo = "6.jpg" },
                new Product { Article = "H542F5", Title = "Linux. Командная строка. Лучшие практики", UnitId = 1, Price = 1799, Author = "Дэниел Джей Барретт", ManufacturerId = 3, CategoryId = 2, Discount = 4, StockQuantity = 5, Description = "Перейдите на новый уровень работы в Linux! Если вы системный администратор, разработчик программного обеспечения, SRE-инженер или пользователь Linux, книга поможет вам работать быстрее, элегантнее и эффективнее.", Photo = "7.jpg" },
                new Product { Article = "C346F5", Title = "Квантовые миры и возникновение пространства-времени", UnitId = 1, Price = 1349, Author = "Шон Кэрролл", ManufacturerId = 3, CategoryId = 2, Discount = 5, StockQuantity = 4, Description = "Шон Кэрролл — физик-теоретик и один из самых известных в мире популяризаторов науки — заставляет нас по-новому взглянуть на физику. Столкновение с главной загадкой квантовой механики полностью поменяет наши представления о пространстве и времени.", Photo = "8.jpg" },
                new Product { Article = "F256G6", Title = "Вселенная. Происхождение жизни, смысл нашего существования и огромный космос", UnitId = 1, Price = 1799, Author = "Шон Кэрролл", ManufacturerId = 3, CategoryId = 2, Discount = 6, StockQuantity = 2, Description = "Знаменитый физик Шон Кэрролл в свойственной ему увлекательной манере объясняет принципы, которые лежат в основах научных революций от Дарвина до Эйнштейна, и показывает как невероятные научные открытия последнего столетия изменили наш мир.", Photo = null },
                new Product { Article = "J532V5", Title = "Пушкин. Бродский. Империя и судьба. В 2-х томах (комплект из 2-х книг)", UnitId = 1, Price = 529, Author = "Яков Гордин", ManufacturerId = 4, CategoryId = 3, Discount = 8, StockQuantity = 6, Description = "Первая книга двухтомника «Пушкин. Бродский. Империя и судьба» пронизана пушкинской темой. Пушкин — «певец империи и свободы» — присутствует даже там, где он впрямую не упоминается, ибо его судьба, как и судьба других героев книги, органично связана с трагедией великой империи.", Photo = "10.jpg" },
                new Product { Article = "G643F4", Title = "Иосиф Бродский. Избранные эссе (комплект из 6-ти книг)", UnitId = 1, Price = 4925, Author = "Иосиф Бродский", ManufacturerId = 5, CategoryId = 3, Discount = 2, StockQuantity = 24, Description = "Шесть сборников избранных эссе Иосифа Бродского (1940-1996), великого поэта, драматурга, мыслителя, лауреата Нобелевской премии по литературе (1987): «Будущее или далекое прошлое», «Верь своей боли», «Как читать книгу», «О русской литературе», «О тирании», «Путеводитель по переименованному городу». Все тексты представлены на английском языке и в переводе на русский и открывают автора не только как поэта, но как историка, критика, и глубокого и ироничного мыслителя.", Photo = "11.jpg" },
                new Product { Article = "J326V5", Title = "Тысячелетие императорской керамикиv", UnitId = 1, Price = 2599, Author = "Янь Чуннянь Янь Чуннянь", ManufacturerId = 5, CategoryId = 3, Discount = 5, StockQuantity = 0, Description = "Фарфор стал величайшим символом китайской культуры. Это одно из выдающихся изобретений, внесших неоценимый вклад в мировую цивилизацию.", Photo = "12.jpg" },
                new Product { Article = "J632F6", Title = "Вечные спутники: Портреты из всемирной литературы", UnitId = 1, Price = 1599, Author = "Дмитрий Мережковский", ManufacturerId = 5, CategoryId = 3, Discount = 0, StockQuantity = 6, Description = "Книга \"Вечные спутники\" - это цикл критических очерков о культуре и великих литераторах, сопровождавших жизнь и творчество русского писателя, поэта, литературного критика и общественного деятеля Дмитрия Мережковского (1865–1941).", Photo = "13.jpg" },
                new Product { Article = "G632H6", Title = "Формирование литературной репутации Н.Г.Чернышевского в ХIX-XXI веках", UnitId = 1, Price = 1349, Author = "Дмитрий Щербаков", ManufacturerId = 6, CategoryId = 3, Discount = 2, StockQuantity = 8, Description = "Монография Д. А. Щербакова - новаторская. Поэтапно рассмотрены не только многочисленные суждения известных отечественных и зарубежных критиков, литературоведов, философов и политиков, различным образом характеризовавших Н. Г. Чернышевского в связи и вне связи со знаменитым романом \"Что делать?", Photo = "14.jpg" },
                new Product { Article = "M642E5", Title = "Теория искусства. Краткий путеводитель", UnitId = 1, Price = 879, Author = "Роджер Осборн, Дэн Стерджис", ManufacturerId = 6, CategoryId = 3, Discount = 3, StockQuantity = 2, Description = null, Photo = "15.jpg" },
                new Product { Article = "G543F5", Title = "Религиозные верования с древнейших времен до наших дней", UnitId = 1, Price = 879, Author = "Дмитрий Щербаков", ManufacturerId = 7, CategoryId = 3, Discount = 4, StockQuantity = 6, Description = "Настоящее издание представляет собой сборник переводов лекций по истории дохристианских и нехристианских религий, прочитанных в Лондоне в период с 1888 по 1891 гг. авторитетными исследователями данного раздела религиоведения.", Photo = "16.jpg" },
                new Product { Article = "B653G6", Title = "Русский язык: Первые шаги. Часть 3. Учебное пособие", UnitId = 1, Price = 2699, Author = "Любовь Беликова, Инна Ерофеева, Татьяна Шутова", ManufacturerId = 8, CategoryId = 4, Discount = 8, StockQuantity = 9, Description = "Пособие является завершающей частью учебного комплекса. Третья часть содержит 10 уроков (21-30, последний-повторительный). Усвоение лексико-грамматического материала рассчитано примерно на 200-240 часов аудиторных занятий.", Photo = "17.jpg" },
                new Product { Article = "J735J7", Title = "Синтетический образ индивидуального психического мира", UnitId = 1, Price = 1099, Author = "Сергей Моргачев", ManufacturerId = 8, CategoryId = 3, Discount = 9, StockQuantity = 4, Description = "Психика подобна определенным объектам, это фиксируют сами люди в языке и искусстве. В данном исследовании рассматриваются в этом плане образы сосуда, воронки, дерева и крепости.", Photo = "18.jpg" },
                new Product { Article = "H436H7", Title = "Английский язык в спорте: Учебное пособие", UnitId = 1, Price = 1999, Author = "Екатерина Габарта, Ирина Игнатьева", ManufacturerId = 9, CategoryId = 4, Discount = 2, StockQuantity = 0, Description = "Учебное пособие подготовлено для слушателей, изу чающих английский язык как язык специальности", Photo = "19.jpg" },
                new Product { Article = "H475R5", Title = "Лексика и грамматика современного китайского языка (к тому II учебника «Новый практический курс китайского языка» под редакцией Лю Сюня): учебное пособие", UnitId = 1, Price = 608, Author = "Татьяна Лопаткина, Софья Маннапова", ManufacturerId = 10, CategoryId = 4, Discount = 25, StockQuantity = 12, Description = "Пособие выступает дополнением ко второму тому учебника «Новый практический курс китайского языка» (под редакцией Лю Сюня).", Photo = "20.jpg" }
            );

            modelBuilder.Entity<OrderStatus>().HasData(
                new OrderStatus { StatusId = 1, StatusName = "Новый" },
                new OrderStatus { StatusId = 2, StatusName = "В обработке" },
                new OrderStatus { StatusId = 3, StatusName = "Завершен" }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderDate = new DateTime(2025, 2, 27), DeliveryDate = new DateTime(2025, 4, 20), UserId = 10, PickupCode = 901, StatusId = 3 },
                new Order { OrderId = 2, OrderDate = new DateTime(2025, 3, 28), DeliveryDate = new DateTime(2025, 4, 21), UserId = 7, PickupCode = 789, StatusId = 2 },
                new Order { OrderId = 3, OrderDate = new DateTime(2026, 2, 20), DeliveryDate = new DateTime(2026, 4, 22), UserId = null, PickupCode = 852, StatusId = 3 },
                new Order { OrderId = 4, OrderDate = new DateTime(2026, 3, 1), DeliveryDate = new DateTime(2026, 4, 23), UserId = null, PickupCode = 458, StatusId = 2 },
                new Order { OrderId = 5, OrderDate = new DateTime(2026, 3, 17), DeliveryDate = new DateTime(2026, 4, 24), UserId = null, PickupCode = 905, StatusId = 3 },
                new Order { OrderId = 6, OrderDate = new DateTime(2026, 3, 21), DeliveryDate = new DateTime(2026, 4, 25), UserId = 7, PickupCode = 781, StatusId = 3 },
                new Order { OrderId = 7, OrderDate = new DateTime(2026, 3, 31), DeliveryDate = new DateTime(2026, 4, 26), UserId = null, PickupCode = 128, StatusId = 3 },
                new Order { OrderId = 8, OrderDate = new DateTime(2026, 4, 2), DeliveryDate = new DateTime(2026, 4, 27), UserId = 9, PickupCode = 908, StatusId = 1 },
                new Order { OrderId = 9, OrderDate = new DateTime(2026, 4, 3), DeliveryDate = new DateTime(2026, 4, 28), UserId = null, PickupCode = 719, StatusId = 1 },
                new Order { OrderId = 10, OrderDate = new DateTime(2026, 5, 30), DeliveryDate = new DateTime(2026, 4, 29), UserId = 10, PickupCode = 910, StatusId = 1 }
            );

            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem { OrderItemId = 1, OrderId = 1, ProductArticle = "А112Т4", Quantity = 2 },
                new OrderItem { OrderItemId = 2, OrderId = 2, ProductArticle = "G843H5", Quantity = 1 },
                new OrderItem { OrderItemId = 3, OrderId = 2, ProductArticle = "А112Т4", Quantity = 1 },
                new OrderItem { OrderItemId = 4, OrderId = 3, ProductArticle = "D325D4", Quantity = 10 },
                new OrderItem { OrderItemId = 5, OrderId = 4, ProductArticle = "F325D4", Quantity = 5 },
                new OrderItem { OrderItemId = 6, OrderId = 4, ProductArticle = "D325D4", Quantity = 4 },
                new OrderItem { OrderItemId = 7, OrderId = 5, ProductArticle = "G432G6", Quantity = 20 },
                new OrderItem { OrderItemId = 8, OrderId = 6, ProductArticle = "А112Т4", Quantity = 2 },
                new OrderItem { OrderItemId = 9, OrderId = 6, ProductArticle = "G843H5", Quantity = 2 },
                new OrderItem { OrderItemId = 10, OrderId = 7, ProductArticle = "C346F5", Quantity = 3 },
                new OrderItem { OrderItemId = 11, OrderId = 7, ProductArticle = "F256G6", Quantity = 3 },
                new OrderItem { OrderItemId = 12, OrderId = 8, ProductArticle = "F325D4", Quantity = 1 },
                new OrderItem { OrderItemId = 13, OrderId = 8, ProductArticle = "G432G6", Quantity = 1 },
                new OrderItem { OrderItemId = 14, OrderId = 8, ProductArticle = "H542F5", Quantity = 20 },
                new OrderItem { OrderItemId = 15, OrderId = 9, ProductArticle = "J532V5", Quantity = 5 },
                new OrderItem { OrderItemId = 16, OrderId = 9, ProductArticle = "F256G6", Quantity = 1 },
                new OrderItem { OrderItemId = 17, OrderId = 10, ProductArticle = "F256G6", Quantity = 5 },
                new OrderItem { OrderItemId = 18, OrderId = 10, ProductArticle = "J532V5", Quantity = 5 }
            );
        }
    }
}