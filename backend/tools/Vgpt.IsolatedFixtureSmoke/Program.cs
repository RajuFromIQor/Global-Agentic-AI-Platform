try
{
    await new Vgpt.IntegrationTests.IsolatedFixtureBrowserSessionTests()
        .Fixture_session_requires_secret_and_existing_active_identity_then_uses_normal_authorization();
    Console.WriteLine("Isolated fixture browser-session integration scenario passed (direct harness).");
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine($"Isolated fixture browser-session scenario failed: {exception.GetType().Name}: {exception.Message}");
    return 1;
}
