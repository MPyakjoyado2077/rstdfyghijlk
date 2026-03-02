using Domain.Entities;
using Infrastructure.Service;

var userService = new UserService();
var postService = new PostService();
var likesService = new LikeService();
var commentService = new CommentService();
while (true)
{
    Console.Clear();
    Console.WriteLine("1. Create User");
    Console.WriteLine("2. All Users");
    Console.WriteLine("3. Create Post");
    Console.WriteLine("4. Add Like to Post ");
    Console.WriteLine("5. Show Top 5  Posts");
    Console.WriteLine("0. Exit");
    Console.Write("\nEnter your choice: ");
    if (!int.TryParse(Console.ReadLine(), out int choice))
        continue;

    switch (choice)
    {
        case 1:
            await CreateUser();
            break;
        case 2:
            await GetAllUsers();
            break;
        case 3:
            await CreatePost();
            break;
        case 4:
            await AddLike();
            break;
        case 5:
            await GetTopPosts();
            break;
       
        case 0:
            return;
        default:
            Console.WriteLine("Wrong choice!");
            break;
    }
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}
async Task CreateUser()
{
    Console.Write("Enter Username: ");
    string username = Console.ReadLine();
    Console.Write("Enter Full Name: ");
    string fullName = Console.ReadLine();

    var user = new Users
    {
        UserName = username,
        FullName = fullName,
        RegistrationDate = DateTime.Now,
    };
    await userService.CreateUserAsync(user);
    Console.WriteLine("User created successfully!");
}

async Task GetAllUsers()
{
    var users = await userService.GetAllUsersAsync();
    Console.WriteLine("\nID | Username | Full Name");
    foreach (var u in users)
    {
        Console.WriteLine($"{u.Id} | {u.UserName} | {u.FullName}");
    }
}

async Task CreatePost()
{
    Console.Write("Enter User ID: ");
    int uid = int.Parse(Console.ReadLine());
    Console.Write("Enter Content: ");
    string content = Console.ReadLine();

    var post = new Post
    {
        UserId = uid,
        Context = content,
        CreationDate = DateTime.Now,
        LikesCount = 0,
    };
    await postService.CreatePostAsync(post);
}

async Task AddLike()
{
    Console.Write("Post ID: ");
    int pid = int.Parse(Console.ReadLine());
    Console.Write("User ID: ");
    int uid = int.Parse(Console.ReadLine());

    var like = new Likes
    {
        PostId = pid,
        UserId = uid,
        LikeDate = DateTime.Now,
        
    };
    await likesService.AddLikeAsync(like,pid);
}

async Task GetTopPosts()
{
    var top = await postService.GetTop5Post();
    Console.WriteLine("\n--- TOP 5 POSTS ---");
    foreach (var p in top)
    {
        Console.WriteLine($"ID: {p.PostId} | Likes: {p.LikesCount} | Content: {p.Content}");
    }
}

