using libCompEmp;

namespace CEConsole;

public static class AppContextInitializer
{
    public static (ApplicationContext context, Repository repo, CEFactory factory) Initialize()
    {
        var ctx = new ApplicationContext();
        var repo = new Repository(ctx);
        var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        return (ctx, repo, factory);
    }
}
