using Admiral.Playwright.Pages.Components.Layout;

namespace Admiral.Playwright.Integration.Wasm;

[Category("Wasm")]
public sealed class WasmTests : BrowserTest
{
    [Test]
    public async Task ListsKeepNestedSpacingAndDirectIconUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/lists");

        var nested = page.GetByTestId("lists-nested-demo").Locator("ul");
        await Assertions.Expect(nested).ToHaveCSSAsync("margin-block-start", "16px");
        await Assertions.Expect(nested).ToHaveCSSAsync("row-gap", "4px");

        await page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = page.GetByTestId("lists-theme-demo");
        await Assertions.Expect(demo.Locator("ol")).ToHaveCSSAsync("list-style-type", "decimal");
        await Assertions.Expect(demo.Locator(".admiral-list-icon svg")).ToBeVisibleAsync();
    }

    [Test]
    public async Task PillsKeepKeyboardActionsAndNativeBadgeShapeUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/pills");

        var demo = page.GetByTestId("pills-admiral-demo");
        var pill = demo.GetByRole(AriaRole.Button, new() { Name = "Details", Exact = true });
        await pill.PressAsync("Space");
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("Clicks: 1");
        await Assertions.Expect(pill).ToHaveCSSAsync("outline-style", "solid");

        await page.Locator("[data-doc-tab=theme]").ClickAsync();
        await Assertions.Expect(page.GetByTestId("pills-native-badge")).ToHaveCSSAsync("border-radius", "10px");
    }

    [Test]
    public async Task TagKeepsStatusHoverInBothTabsUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/tag");

        var admiral = page.GetByTestId("tag-admiral-demo");
        await admiral.GetByRole(AriaRole.Checkbox, new() { Name = "Background", Exact = true }).CheckAsync();
        var tag = admiral.GetByRole(AriaRole.Button, new() { Name = "Long status to test truncation", Exact = true });
        await tag.HoverAsync();
        await Assertions.Expect(tag).ToHaveCSSAsync("background-color", "rgb(195, 244, 211)");

        await page.Locator("[data-doc-tab=theme]").ClickAsync();
        var native = page.GetByTestId("tag-radzen-demo").GetByRole(AriaRole.Button, new() { Name = "Success", Exact = true });
        await native.HoverAsync();
        await Assertions.Expect(native).ToHaveCSSAsync("background-color", "rgb(195, 244, 211)");
    }

    [Test]
    public async Task ChipKeepsKeyboardSelectionAndRemovalIndependentUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/chips");

        var demo = page.GetByTestId("chip-admiral-demo");
        var selection = demo.Locator(".admiral-chip__action");
        await selection.PressAsync("Space");
        await Assertions.Expect(selection).ToHaveAttributeAsync("aria-pressed", "true");
        await demo.GetByRole(AriaRole.Button, new() { Name = "Remove filter" }).PressAsync("Enter");
        await Assertions.Expect(demo.Locator("output")).ToHaveTextAsync("Selected: True · Last event: Close");
    }

    [Test]
    public async Task BadgeAndNativeVariantsWorkUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/badge");

        var admiral = page.GetByTestId("badge-admiral-demo");
        await admiral.GetByRole(AriaRole.Combobox, new() { Name = "Dimension" }).SelectOptionAsync("S");
        await Assertions.Expect(admiral.Locator(".rz-badge")).ToHaveCSSAsync("height", "16px");

        await page.Locator("[data-doc-tab=theme]").ClickAsync();
        var native = page.GetByTestId("badge-radzen-demo");
        await native.GetByRole(AriaRole.Combobox, new() { Name = "Variant" }).SelectOptionAsync("Outlined");
        await Assertions.Expect(native.Locator(".rz-badge")).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
    }

    [Test]
    public async Task SkeletonAndPulseHonorReducedMotionUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await page.GotoAsync(host.Url + "components/skeleton");

        var pulse = page.GetByTestId("pulse-admiral-demo").Locator(".admiral-pulse");
        await Assertions.Expect(pulse).ToHaveCSSAsync("width", "12px");
        Assert.That(await pulse.EvaluateAsync<string>("el => getComputedStyle(el, '::before').content"), Is.EqualTo("none"));

        await page.Locator("[data-doc-tab=theme]").ClickAsync();
        var demo = page.GetByTestId("skeleton-radzen-demo");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Animation" }).SelectOptionAsync("Wave");
        var skeleton = demo.Locator(".rz-skeleton-wave");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("animation-name", "none");
        await Assertions.Expect(skeleton).ToHaveCSSAsync("height", "24px");
    }

    [Test]
    public async Task StatusIndicatorLoadsItsIconUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/status-indicator");

        var demo = page.GetByTestId("status-indicator-admiral-demo");
        var indicator = demo.GetByRole(AriaRole.Status);
        await Assertions.Expect(indicator.Locator("svg")).ToBeVisibleAsync();
        await demo.GetByRole(AriaRole.Checkbox, new() { Name = "Icon at end" }).CheckAsync();
        await Assertions.Expect(indicator.Locator(":scope > :last-child svg")).ToBeVisibleAsync();
    }

    [Test]
    public async Task ProgressAndSpinnerRespectReducedMotionUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await page.GotoAsync(host.Url + "components/progress");

        var progress = page.GetByRole(AriaRole.Progressbar, new() { Name = "Uploading documents" });
        var value = page.GetByTestId("progress-admiral-demo").GetByRole(AriaRole.Spinbutton);
        await value.FillAsync("12.5");
        await value.PressAsync("Tab");
        await Assertions.Expect(progress).ToHaveAttributeAsync("aria-valuenow", "12.5");
        await Assertions.Expect(progress.Locator("span")).ToHaveCSSAsync("transition-duration", "0s");

        await page.GotoAsync(host.Url + "components/spinner");
        var spinner = page.GetByTestId("spinner-admiral-demo").GetByRole(AriaRole.Alert);
        await Assertions.Expect(spinner.Locator("svg")).ToHaveCSSAsync("animation-name", "none");
        await page.Locator("[data-doc-tab=theme]").ClickAsync();
        var circle = page.GetByRole(AriaRole.Progressbar, new() { Name = "Radzen loading progress" });
        await Assertions.Expect(circle.Locator(".rz-progressbar-circular-value")).ToHaveCSSAsync("stroke-dasharray", "28px, 100px");
    }

    [Test]
    public async Task NotificationsWorkUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/notification-item");

        var notice = page.GetByTestId("notification-item-demo").Locator(".admiral-notification-item--info");
        await notice.GetByRole(AriaRole.Button, new() { Name = "Close notification" }).ClickAsync();
        await Assertions.Expect(notice).ToHaveCountAsync(0);

        await page.GotoAsync(host.Url + "components/toast");
        await page.GetByRole(AriaRole.Checkbox, new() { Name = "AutoDeleteTime: 5 s" }).UncheckAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = "Info", Exact = true }).ClickAsync();
        var toasts = page.GetByRole(AriaRole.Region, new() { Name = "Notifications" });
        await Assertions.Expect(toasts.GetByText("Info · message 1")).ToBeInViewportAsync();
        await toasts.GetByRole(AriaRole.Button, new() { Name = "Close notification" }).ClickAsync();
        await Assertions.Expect(toasts.GetByText("Info · message 1")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task ScrollContainerFocusesAndScrollsUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/scroll-container");

        var region = page.GetByRole(AriaRole.Region, new() { Name = "Admiral scroll area" });
        await page.Locator("[data-doc-tab=api]").PressAsync("Tab");
        await Assertions.Expect(region).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("ArrowDown");
        await page.WaitForFunctionAsync("() => document.activeElement.scrollTop > 0");
    }

    [Test]
    public async Task AccordionExpandsAndAppliesCompactSizeUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/accordion");

        var demo = page.GetByTestId("accordion-demo");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" }).SelectOptionAsync("m");
        var header = demo.GetByRole(AriaRole.Button, new() { Name = "Payment details" });
        await Assertions.Expect(header).ToHaveCSSAsync("font-size", "14px");
        await header.ClickAsync();
        await Assertions.Expect(demo.GetByRole(AriaRole.Status)).ToHaveTextAsync("Opened section 1");
    }

    [Test]
    public async Task ModalOpensAndReturnsActionUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/modal");

        var demo = page.GetByTestId("modal-demo");
        await demo.GetByRole(AriaRole.Button, new() { Name = "Open dialog" }).ClickAsync();
        var modal = page.GetByRole(AriaRole.Dialog, new() { Name = "Transaction details" });
        await modal.GetByRole(AriaRole.Button, new() { Name = "Confirm" }).ClickAsync();
        await Assertions.Expect(demo.GetByRole(AriaRole.Status)).ToHaveTextAsync("Confirmed");
    }

    [Test]
    public async Task SideMenuExpandsAndNavigatesUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/side-menu");

        var menu = page.GetByRole(AriaRole.Navigation, new() { Name = "Admiral sections" });
        await page.GetByRole(AriaRole.Checkbox, new() { Name = "Open reports from the application" }).CheckAsync();
        await menu.GetByRole(AriaRole.Link, new() { Name = "Monthly report" }).ClickAsync();
        await Assertions.Expect(page).ToHaveURLAsync(host.Url + "components/pagination");
    }

    [Test]
    public async Task BreadcrumbsKeepLinksAndCompactSizeUnderStaticProjectSubpathAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", width: 390, height: 800, url: host.Url);
        page.SetDefaultTimeout(20000);
        await page.AddInitScriptAsync("localStorage.setItem('admiral-docs-culture', 'en')");
        await page.GotoAsync(host.Url + "components/breadcrumbs");

        var demo = page.GetByTestId("breadcrumb-demo");
        await demo.GetByRole(AriaRole.Combobox, new() { Name = "Size" }).SelectOptionAsync("s");
        var nav = demo.GetByRole(AriaRole.Navigation, new() { Name = "Page path" });
        await Assertions.Expect(nav.Locator("[aria-current=page]")).ToHaveCSSAsync("font-size", "12px");
        await nav.GetByRole(AriaRole.Link, new() { Name = "Components" }).ClickAsync();
        await Assertions.Expect(page).ToHaveURLAsync(host.Url + "components/link");
    }

    [Test]
    public async Task FragmentLinkKeepsStaticProjectSubpathAndQueryAsync()
    {
        var host = Own(await AppHost.StartWasmAsync());
        var (_, page) = await NewPageAsync(culture: "en", url: host.Url);
        page.SetDefaultTimeout(20000);
        var route = host.Url + "components/link?source=docs";
        await page.GotoAsync(route);
        var link = page.GetByRole(AriaRole.Link, new() { Name = "Details", Exact = true });
        await link.WaitForAsync();
        Assert.That(await link.GetAttributeAsync("href"), Is.EqualTo(route + "#link-demo-target"));
        await link.PressAsync("Enter");
        await Assertions.Expect(page).ToHaveURLAsync(route + "#link-demo-target");
        await Assertions.Expect(page.Locator(".admiral-component-playground output")).ToHaveTextAsync(new Regex(@":\s*1$"));
    }

    [TestCase(1280, 850)]
    [TestCase(390, 800)]
    public async Task ExamplesWorkUnderStaticProjectSubpathAsync(int width, int height)
    {
        // Arrange: publish the static WASM site and monitor subpath asset requests.
        var host = Own(await AppHost.StartWasmAsync());
        var url = host.Url;
        var routes = new[]
        {
            "/",
            "/components/layout",
            "/components/grid",
            "/layout",
            "/regression/layout",
            "/components/button",
            "/components/button-groups",
            "/components/icon-button-group",
            "/components/menu-button",
            "/components/overflow-menu",
            "/components/action-bar",
            "/components/segmented-control",
            "/components/content-switcher",
            "/components/multi-button",
            "/components/text-button-menu",
            "/components/tag-menu",
            "/components/floating-button",
            "/components/floating-button-menu",
            "/components/checkbox",
            "/components/select",
            "/components/phone-number-input",
            "/tables",
            "/components/tooltip",
            "/basics/colors",
            "/guide/getting-started",
            "/guide/integration",
            "/components/typography",
            "/components/switch",
            "/components/tabs"
        };
        var viewport = new
        {
            width,
            height
        };
        var (context, page) = await NewPageAsync(width: width, height: height, url: url);
        page.SetDefaultTimeout(20000);
        var consoleErrors = new HashSet<string>();
        var missing = new HashSet<string>();
        var rootAssets = new HashSet<string>();
        var fixtureResponses = new HashSet<string>();
        const string prefix = "/admiral-radzen/";
        page.Console += (_, message) =>
        {
            if (message.Type != "error")
            {
                return;
            }

            var source = message.Location;
            if (Regex.IsMatch(message.Text, "^Failed to load resource:.*404"))
            {
                return;
            }

            consoleErrors.Add(message.Text + " @ " + source);
        };
        page.Request += (_, request) =>
        {
            var path = new Uri(request.Url).AbsolutePath;
            if (path.StartsWith("/_content/") || path.StartsWith("/_framework/"))
            {
                rootAssets.Add(path);
            }
        };
        page.Response += (_, response) =>
        {
            var path = new Uri(response.Url).AbsolutePath;
            if (path.StartsWith(prefix + "css/fonts/") && response!.Status == 200)
            {
                fixtureResponses.Add(path);
            }

            if (response!.Status >= 400
                && !(response!.Status == 404 && routes.Skip(1).Any(route => path == prefix.TrimEnd('/') + route)))
            {
                missing.Add($"{response!.Status} {path}");
            }
        };
        var fontFixtureDir = Environment.GetEnvironmentVariable("ADMIRAL_FONT_FIXTURE_DIR");

        // Act: open the statically hosted application.
        var response = await page.GotoAsync(url);

        // Assert: the index loads with the default language and sufficient contrast.
        Assert.That(response!.Status, Is.EqualTo(200), "Index must return 200");

        await page.GetByRole(
            AriaRole.Heading,
            new PageGetByRoleOptions { Name = "Документация компонентов" }).WaitForAsync();

        // Assert
        Assert.That(await page.Locator("html").GetAttributeAsync("lang"), Is.EqualTo("ru"), "RU is default");

        var lightBackground = await page.Locator(".docs-shell").GetCssAsync("background-color");
        var homeLink = page.Locator("#main-content a").First;
        var lightLinkColor = await homeLink.GetCssAsync("color");

        // Assert
        Assert.That(
            ColorContrast.Ratio(lightLinkColor, lightBackground) >= 4.5,
            Is.True,
            $"Light home link contrast: {lightLinkColor} on {lightBackground}");

        // Act: switch documentation to English.
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "EN", Exact = true }).ClickAsync();

        // Assert
        await page.GetByRole(
            AriaRole.Heading,
            new PageGetByRoleOptions { Name = "Component documentation" }).WaitForAsync();

        Assert.That(
            await page.EvaluateAsync<string>("() => localStorage.getItem('admiral-docs-culture')"),
            Is.EqualTo("en"));

        // Act: switch the static application to the dark theme.
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Switch theme" }).ClickAsync();

        // Assert
        await page.WaitForFunctionAsync("""
            () => document.getElementById('admiral-theme')?.href.includes('/admiral-dark-base.css')
            """);

        Assert.That(
            await page.EvaluateAsync<string>("() => localStorage.getItem('admiral-docs-theme')"),
            Is.EqualTo("admiral-dark"));
        await page.WaitForFunctionAsync(
            """
            (previous) => getComputedStyle(document.querySelector('.docs-shell')).backgroundColor !== previous
            """,
            lightBackground);
        var darkBackground = await page.Locator(".docs-shell").GetCssAsync("background-color");
        var darkLinkColor = await homeLink.GetCssAsync("color");

        Assert.That(
            ColorContrast.Ratio(darkLinkColor, darkBackground) >= 4.5,
            Is.True,
            $"Dark home link contrast: {darkLinkColor} on {darkBackground}");

        // Act & assert: open and reload deep links through the genuine 404 fallback.
        foreach (var route in routes[1..])
        {
            // Act
            response = await page.GotoAsync(url[..^1] + route);

            // Assert
            Assert.That(response!.Status, Is.EqualTo(404), $"{route}: static fallback uses 404.html");
            await page.Locator("h1").First.WaitForAsync();

            // Act
            await page.ReloadAsync();

            // Assert
            await page.Locator("h1").First.WaitForAsync();
            var content = route is "/layout" or "/regression/layout" ? ".admiral-grid-guide" : (route == "/basics/colors") ? "[data-color-token=\"--rz-primary\"]" : ((route == "/guide/integration") ? ".docs-code-example" : ".admiral-component-playground");

            Assert.That(
                await page.Locator(content).CountAsync() > 0,
                Is.True,
                $"{route}: shared documentation content renders");
            Assert.That(
                await page.EvaluateAsync<string>("() => localStorage.getItem('admiral-docs-culture')"),
                Is.EqualTo("en"));
            Assert.That(
                await page.Locator("#admiral-theme").GetAttributeAsync("href"),
                Does.Match(new Regex("admiral-dark-base\\.css")));
        }

        // Act & assert: switch the active panel in the shared Tabs example.
        await page.GotoAsync(url + "components/tabs");
        var tabsDemo = page.GetByTestId("tabs-admiral-demo");
        var tabList = tabsDemo.GetByRole(AriaRole.Tablist, new() { Name = "Account sections" });
        var settingsTab = tabList.GetByRole(AriaRole.Tab, new() { Name = "Account settings" });
        await tabList.PressAsync("End");
        await Assertions.Expect(tabList).ToHaveAttributeAsync("aria-activedescendant", (await settingsTab.GetAttributeAsync("id"))!);
        await tabList.PressAsync("Enter");
        await Assertions.Expect(tabsDemo.GetByRole(AriaRole.Tabpanel)).ToHaveTextAsync("Account preferences");

        // Act: exercise the shared switch example.
        await page.GotoAsync(url + "components/switch");

        var switchDemo = page.GetByTestId("switch-playground");

        // Act
        await switchDemo.Locator("label.rz-label").ClickAsync();

        // Assert
        await page.WaitForFunctionAsync("() => document.getElementById('switch-playground')?.checked === true");

        // Act
        await switchDemo.GetByRole(
            AriaRole.Checkbox,
            new LocatorGetByRoleOptions { Name = "ReadOnly", Exact = true }).CheckAsync();

        // Assert
        await page.WaitForFunctionAsync("() => document.getElementById('switch-playground')?.disabled === true");

        Assert.That(await switchDemo.GetByRole(AriaRole.Status).InnerTextAsync(), Does.Match(new Regex("true.*1")));

        // Act: invoke a button callback in WASM.
        await page.GotoAsync(url + "components/button");

        var button = page.Locator(".admiral-component-playground__preview button").First;

        // Act
        await button.ClickAsync();

        // Assert
        Assert.That(
            await page.Locator(".admiral-component-playground__preview").First.InnerTextAsync(),
            Does.Match(new Regex("Click count:\\s*1")));

        // Act: follow a related-component link.
        await page.GotoAsync(url + "components/checkbox");

        var relatedLink = page.Locator("#main-content").GetByRole(
            AriaRole.Link,
            new LocatorGetByRoleOptions { Name = "Checkbox groups" });

        // Assert
        await relatedLink.WaitForAsync();

        // Assert: related links retain the project subpath.
        Assert.That(
            new Uri(new Uri(url), await relatedLink.GetAttributeAsync("href")).AbsolutePath,
            Is.EqualTo("/admiral-radzen/components/checkbox-group"),
            "Shared page link stays in project subpath");

        // Act
        await relatedLink.ClickAsync();

        // Assert
        await page.Locator("#main-content").GetByRole(
            AriaRole.Heading,
            new LocatorGetByRoleOptions { Name = "Checkbox groups", Exact = true }).WaitForAsync();

        // Shared group links must resolve under the static site's project prefix.
        await page.GotoAsync(url + "components/button-groups");
        var iconGroups = page.Locator("#main-content").GetByRole(AriaRole.Link,
            new() { Name = "IconButtonGroup has its own page", Exact = true });
        Assert.That(new Uri(new Uri(url), await iconGroups.GetAttributeAsync("href")).AbsolutePath,
            Is.EqualTo("/admiral-radzen/components/icon-button-group"));
        await iconGroups.ClickAsync();
        await page.Locator("#main-content").GetByRole(AriaRole.Heading,
            new() { Name = "IconButtonGroup", Exact = true }).WaitForAsync();
        var textGroups = page.Locator("#main-content").GetByRole(AriaRole.Link,
            new() { Name = "ButtonGroup page", Exact = true });
        Assert.That(new Uri(new Uri(url), await textGroups.GetAttributeAsync("href")).AbsolutePath,
            Is.EqualTo("/admiral-radzen/components/button-groups"));
        await textGroups.ClickAsync();
        await page.Locator("[data-doc-tab=theme]").ClickAsync();
        var groupPreview = page.Locator(".admiral-component-playground__preview").First;
        var directGroup = groupPreview.GetByRole(AriaRole.Group, new() { Name = "Document actions", Exact = true });
        await directGroup.GetByRole(AriaRole.Button).First.ClickAsync();
        await Assertions.Expect(groupPreview.Locator("output")).ToHaveTextAsync(new Regex(@"Clicks:\s*1$"));
        var disableLast = page.GetByLabel("Disabled · last", new() { Exact = true });
        await disableLast.UncheckAsync();
        await Assertions.Expect(directGroup.GetByRole(AriaRole.Button).Last).ToBeEnabledAsync();
        await disableLast.CheckAsync();
        await Assertions.Expect(directGroup.GetByRole(AriaRole.Button).Last).ToBeDisabledAsync();
        await Assertions.Expect(directGroup.GetByRole(AriaRole.Button).Last).ToHaveCSSAsync("color", "rgb(81, 83, 87)");

        // Floating action links and both implementations work under the project prefix.
        await page.GotoAsync(url + "components/floating-button");
        var floatingMenuLink = page.Locator("#main-content a[href='components/floating-button-menu']");
        Assert.That(new Uri(new Uri(url), await floatingMenuLink.GetAttributeAsync("href")).AbsolutePath,
            Is.EqualTo("/admiral-radzen/components/floating-button-menu"));
        await floatingMenuLink.ClickAsync();
        var floatingTrigger = page.Locator(".admiral-floating-button-menu").First.Locator(":scope > button");
        await floatingTrigger.ClickAsync();
        await Assertions.Expect(floatingTrigger.Locator("[data-admiral-icon-loaded='service/close-outline'] svg")).ToBeVisibleAsync();
        await floatingTrigger.ClickAsync();
        await Assertions.Expect(floatingTrigger).ToHaveAttributeAsync("aria-expanded", "false");
        await page.Locator("#main-content a[href='components/floating-button']").ClickAsync();
        await page.Locator("[data-doc-tab=theme]").ClickAsync();
        var floatingDirect = page.Locator(".admiral-component-playground__preview .rz-button.admiral-floating-button");
        await floatingDirect.ClickAsync();
        await Assertions.Expect(page.Locator(".admiral-component-playground__preview output")).ToHaveTextAsync(new Regex(@"Clicks:\s*1$"));
        await page.GetByLabel("Disabled", new() { Exact = true }).CheckAsync();
        await Assertions.Expect(floatingDirect).ToBeDisabledAsync();
        await Assertions.Expect(floatingDirect.Locator(".admiral-floating-button__content")).ToHaveCSSAsync("color", "rgb(81, 83, 87)");

        // Menu-action pages share working examples with the package consumer.
        foreach (var route in new[] { "menu-button", "overflow-menu", "multi-button", "text-button-menu", "tag-menu" })
        {
            await page.GotoAsync(url + "components/" + route);
            var demo = page.GetByTestId("menu-action-playground");
            var trigger = demo.Locator(".admiral-menu__trigger button");
            await trigger.ClickAsync();
            var menu = page.Locator(".admiral-menu__popup");
            await menu.GetByRole(AriaRole.Menuitem, new() { Name = "Print", Exact = true }).ClickAsync();
            await Assertions.Expect(menu).ToHaveCountAsync(0);
            await Assertions.Expect(demo.Locator("output")).ToContainTextAsync("Actions: 1 · Last: print");
            await page.Locator("[data-doc-tab=theme]").ClickAsync();
            await demo.Locator(".rz-splitbutton-menubutton").ClickAsync();
            var native = page.Locator(".rz-splitbutton-menu:visible");
            await native.GetByRole(AriaRole.Menuitem, new() { Name = "Print", Exact = true }).ClickAsync();
            await Assertions.Expect(demo.Locator("output")).ToContainTextAsync("Actions: 1 · Last: print");
            await page.GetByLabel("Disabled", new() { Exact = true }).CheckAsync();
            await Assertions.Expect(demo.Locator(".rz-splitbutton-menubutton")).ToBeDisabledAsync();
            var related = page.Locator("#main-content a[href='components/menu']");
            Assert.That(new Uri(new Uri(url), await related.GetAttributeAsync("href")).AbsolutePath,
                Is.EqualTo("/admiral-radzen/components/menu"));
        }

        // Both SelectBar mappings and the plain Radzen variant use the same static documentation pages.
        foreach (var selectRoute in new[] { "segmented-control", "content-switcher" })
        {
            await page.GotoAsync(url + "components/" + selectRoute);
            foreach (var nativeSelectBar in new[] { false, true })
            {
                await page.Locator(nativeSelectBar ? "[data-doc-tab=theme]" : "[data-doc-tab=admiral]").ClickAsync();
                var selectDemo = page.GetByTestId("select-bar-playground");
                var selectControl = selectDemo.Locator(nativeSelectBar
                    ? ".rz-selectbar:not(.admiral-segmented-control):not(.admiral-content-switcher)"
                    : ".rz-selectbar");
                await selectControl.WaitForAsync();
                var selectItems = selectControl.Locator(":scope > button");
                await selectItems.Nth(1).ClickAsync();
                await Assertions.Expect(selectDemo.Locator("output")).ToHaveTextAsync("Value: cards · Changes: 1");
                await selectDemo.GetByLabel("Disabled", new() { Exact = true }).CheckAsync();
                await Assertions.Expect(selectItems.Nth(1)).ToBeDisabledAsync();
                await Assertions.Expect(selectControl).ToHaveAttributeAsync("tabindex", "-1");
            }
        }

        // Column selection and tool disabling work without the server-side smoke host.
        await page.GotoAsync(url + "components/action-bar");
        foreach (var nativePane in new[] { false, true })
        {
            await page.Locator(nativePane ? "[data-doc-tab=theme]" : "[data-doc-tab=admiral]").ClickAsync();
            var demo = page.GetByTestId(nativePane ? "group-actions-native-playground" : "group-actions-playground");
            var columnsButton = demo.Locator("[aria-haspopup=dialog]");
            await columnsButton.ClickAsync();
            var columnsPopup = page.Locator(".admiral-group-actions-pane__popup:visible");
            await Assertions.Expect(columnsPopup.GetByRole(AriaRole.Checkbox).First).ToBeFocusedAsync();
            await page.Keyboard.PressAsync("Space");
            await Assertions.Expect(demo.Locator("output")).ToContainTextAsync("Column changes: 1");
            await page.Keyboard.PressAsync("Escape");
            await Assertions.Expect(columnsPopup).ToHaveCountAsync(0);
            await Assertions.Expect(columnsButton).ToBeFocusedAsync();
            await demo.GetByLabel("SettingsButtonsDisabled", new() { Exact = true }).CheckAsync();
            await Assertions.Expect(columnsButton).ToBeDisabledAsync();
        }

        // Optional layout sections must also compose without the smoke host's shell.
        await page.GotoAsync(url + "components/layout");
        foreach (var nativeLayout in new[] { false, true })
        {
            await page.Locator(nativeLayout ? "[data-doc-tab=theme]" : "[data-doc-tab=admiral]").ClickAsync();
            var layoutSample = new LayoutPage(page, nativeLayout);
            foreach (var composition in new[] { "body", "header-body", "header-sidebar-body", "sidebar-body", "header-sidebar-body-footer", "sidebar-body-footer", "body-footer" })
            {
                await layoutSample.Controls.GetByLabel("Composition", new() { Exact = true }).SelectOptionAsync(composition);
                await Assertions.Expect(layoutSample.Demo.Locator("output")).ToContainTextAsync(composition);
                await Assertions.Expect(layoutSample.Footer).ToHaveCountAsync(composition.Contains("footer") ? 1 : 0);
                await Assertions.Expect(layoutSample.Header).ToHaveCountAsync(composition.Contains("header") ? 1 : 0);
                await Assertions.Expect(layoutSample.Sidebar).ToHaveCountAsync(composition.Contains("sidebar") ? 1 : 0);
                var bounds = await layoutSample.MeasureAsync();
                Assert.That(bounds.Root.Height, Is.EqualTo(480).Within(1));
                Assert.That(bounds.Body.Bottom, Is.EqualTo(bounds.Footer?.Top ?? bounds.Root.Bottom).Within(1));
                Assert.That(bounds.Body.Top, Is.EqualTo(bounds.Header?.Bottom ?? bounds.Root.Top).Within(1));
            }
            await layoutSample.Controls.GetByLabel("Composition", new() { Exact = true }).SelectOptionAsync("header-sidebar-body-footer");
            await layoutSample.SetLengthAsync("HeaderHeight", "80px");
            await layoutSample.SetLengthAsync("FooterHeight", "48px");
            await Assertions.Expect(layoutSample.Header).ToHaveCSSAsync("height", "80px");
            await Assertions.Expect(layoutSample.Footer).ToHaveCSSAsync("height", "48px");
        }
        await page.GotoAsync(url + "components/grid");
        foreach (var gridTab in new[] { "admiral", "theme" })
        {
            await page.Locator($"[data-doc-tab={gridTab}]").ClickAsync();
            var tiles = page.Locator(".grid-playground__tile");
            await Assertions.Expect(tiles).ToHaveCountAsync(6);
            for (var i = 0; i < 6; i++)
            {
                await Assertions.Expect(tiles.Nth(i)).ToHaveTextAsync((i + 1).ToString());
            }
        }
        await page.Locator("[data-doc-tab=admiral]").ClickAsync();
        var integration = page.Locator("#main-content a[href=layout]");
        Assert.That(new Uri(new Uri(url), await integration.GetAttributeAsync("href")).AbsolutePath,
            Is.EqualTo("/admiral-radzen/layout"));
        await integration.ClickAsync();
        var rulers = page.Locator(".admiral-grid-guide");
        await Assertions.Expect(rulers).ToHaveCountAsync(2);
        for (var i = 0; i < 2; i++)
        {
            await Assertions.Expect(rulers.Nth(i)).ToHaveCSSAsync("display", "grid");
            await Assertions.Expect(rulers.Nth(i).Locator(".admiral-grid-guide__column:visible")).ToHaveCountAsync(width >= 1024 ? 12 : width >= 768 ? 8 : 4);
            var ruler = await rulers.Nth(i).GetBoundsAsync();
            Assert.That(ruler.X + ruler.Width, Is.LessThanOrEqualTo(width));
            var columns = rulers.Nth(i).Locator(".admiral-grid-guide__column:visible");
            Assert.That((await columns.First.GetBoundsAsync()).Width, Is.GreaterThan(0));
            var last = await columns.Last.GetBoundsAsync();
            Assert.That(last.X + last.Width, Is.LessThanOrEqualTo(ruler.X + ruler.Width + 1));
        }
        await page.ScreenshotAsync(new() { Path = $"{Output}/{width}-static-grid.png", FullPage = true });

        // Act: navigate through the searchable component catalog.
        var catalogToggle = page.GetByRole(
            AriaRole.Button,
            new PageGetByRoleOptions { Name = "Catalog", Exact = true });

        // Act
        if (await catalogToggle.IsVisibleAsync())
        {
            await catalogToggle.ClickAsync();
        }

        await page.GetByRole(
            AriaRole.Searchbox,
            new PageGetByRoleOptions { Name = "Search components" }).FillAsync("slider");

        var sliderLink = page.Locator(".docs-nav a[href=\"components/slider\"]");

        // Act
        await sliderLink.ClickAsync();

        // Assert
        await page.Locator("#main-content").GetByRole(
            AriaRole.Heading,
            new LocatorGetByRoleOptions { Level = 1, Name = "Slider / Range" }).WaitForAsync();

        Assert.That(await sliderLink.GetAttributeAsync("aria-current"), Is.EqualTo("page"));
        if (await catalogToggle.IsVisibleAsync())
        {
            Assert.That(await catalogToggle.GetAttributeAsync("aria-expanded"), Is.EqualTo("false"));
        }

        // Act: exercise the independent direct Radzen checkbox.
        await page.GotoAsync(url + "components/checkbox");
        await page.Locator(".component-doc-tabs [data-doc-tab=\"theme\"]").ClickAsync();

        var directCheckbox = page.Locator("[data-testid=\"checkbox-radzen-demo\"] .rz-chkbox").First;

        // Act
        await directCheckbox.ClickAsync();

        // Assert
        Assert.That(
            await page.Locator("[data-testid=\"checkbox-radzen-result\"]").InnerTextAsync(),
            Does.Match(new Regex("Changes:\\s*1")),
            "Direct Radzen checkbox emits an observable callback");

        // Act: open a selection popup in WASM.
        await page.GotoAsync(url + "components/select");

        var combo = page.Locator(".admiral-component-playground [role=\"combobox\"]").First;

        // Act
        await combo.FocusAsync();
        await page.Keyboard.PressAsync("Enter");

        var popup = page.Locator(".rz-dropdown-panel:visible").Last;

        // Assert
        await popup.WaitForAsync();
        var box = await popup.GetBoundsAsync();

        Assert.That(
            box.Width > 0 && box.Height > 0 && box.X >= -1 && box.X + box.Width <= viewport.width + 1,
            Is.True,
            "Select popup fits horizontal viewport");

        // Act
        await page.Keyboard.PressAsync("Escape");

        // Assert
        await popup.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Hidden });

        // Act & assert: load optional consumer fonts from the project subpath.
        if (!string.IsNullOrEmpty(fontFixtureDir))
        {
            // Act
            await page.AddStyleTagAsync(new PageAddStyleTagOptions { Url = url + "css/admiral-font-opt-in.css" });

            // Assert
            await page.EvaluateAsync("""
                async () => {
                  for (const weight of [400, 500, 550])
                    await document.fonts.load(`${weight} 16px "Admiral WASM Fixture"`);
                }
                """);

            Assert.That(
                await page.Locator("body").GetCssAsync("font-family"),
                Does.Match(new Regex("Admiral WASM Fixture")),
                "WASM body uses consumer font");
            Assert.That(
                await combo.GetCssAsync("font-family"),
                Does.Match(new Regex("Admiral WASM Fixture")),
                "WASM combobox uses consumer font");

            // Act
            await combo.FocusAsync();
            await page.Keyboard.PressAsync("Enter");

            // Assert
            await popup.WaitForAsync();

            Assert.That(
                await popup.GetCssAsync("font-family"),
                Does.Match(new Regex("Admiral WASM Fixture")),
                "WASM popup uses consumer font");

            // Act
            await page.Keyboard.PressAsync("Escape");

            // Assert
            Assert.That(fixtureResponses.Count, Is.EqualTo(3), "All three consumer font weights load over HTTP");
        }

        // Act: change the theme and reload the application.
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Switch theme" }).ClickAsync();
        await page.ReloadAsync();

        // Assert: theme persistence and all asset requests respect static hosting.
        Assert.That(
            await page.Locator("#admiral-theme").GetAttributeAsync("href"),
            Does.Match(new Regex("admiral-base\\.css$")));
        Assert.That(consoleErrors, Is.EqualTo(Array.Empty<object>()), $"Browser console errors at {viewport.width}");
        Assert.That(missing, Is.EqualTo(Array.Empty<object>()), $"Unexpected asset failures at {viewport.width}");
        Assert.That(
            rootAssets,
            Is.EqualTo(Array.Empty<object>()),
            $"Package assets escaped project subpath at {viewport.width}");

        // Act
        TestContext.Progress.WriteLine(Convert.ToString($"WASM static host {viewport.width}px: PASS"));
    }
}
