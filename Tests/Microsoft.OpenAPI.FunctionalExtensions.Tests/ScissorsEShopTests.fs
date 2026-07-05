module Microsoft.OpenAPI.FunctionalExtensions.Tests.ScissorsEShopTests

open NUnit.Framework
open Microsoft.OpenApi
open Microsoft.OpenAPI.FunctionalExtensions.OpenApiReaderTools
open Microsoft.OpenAPI.FunctionalExtensions.OpenApiScissors

[<Test>]
let ``cut transitive includes array items reference for e-shop orders`` () =
    match readSpecification "Specifications/e-shop-example.yaml" with
    | Error e -> Assert.Fail($"Failed to read: %A{e}")
    | Ok doc ->
        let opts = { ScissorsOptions.Empty with IncludePaths = ["/orders"]; Transitive = true }
        let cut = cutDocument doc opts

        Assert.That(cut.Components.Schemas.ContainsKey("Order"), Is.True)
        Assert.That(cut.Components.Schemas.ContainsKey("CartItem"), Is.True)
