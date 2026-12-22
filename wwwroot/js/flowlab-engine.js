// Pure simulation of an ASP.NET Core pipeline: no DOM access.
const FlowlabEngine = (function () {
    const cards = {
        exception: {
            title: 'UseExceptionHandler',
            code: 'app.UseExceptionHandler(a => a.Run(async ctx =>\n{\n    ctx.Response.StatusCode = 500;\n    await ctx.Response.WriteAsync("Something went wrong");\n}));'
        },
        logging: {
            title: 'Logging middleware',
            code: 'app.Use(async (ctx, next) =>\n{\n    app.Logger.LogInformation("--> {Path}", ctx.Request.Path);\n    await next(ctx);\n    app.Logger.LogInformation("<-- {Status}", ctx.Response.StatusCode);\n});'
        },
        auth: {
            title: 'API token check',
            code: 'app.Use(async (ctx, next) =>\n{\n    // Demo only: real apps use UseAuthentication / UseAuthorization.\n    if (!ctx.Request.Headers.ContainsKey("Authorization"))\n    {\n        ctx.Response.StatusCode = 401;\n        return;\n    }\n    await next(ctx);\n});'
        },
        service: {
            title: 'DI: ProductService',
            service: 'builder.Services.AddScoped<IProductService, ProductService>();'
        },
        endpoint: {
            title: 'Endpoint: GET /products',
            code: 'app.MapGet("/products", (IProductService products) => products.GetAllAsync());'
        }
    };

    function run(pipeline, scenario) {
        const trace = [];
        const passed = [];
        let logging = false;
        let handlesErrors = false;

        function finish(status, body, failedAt) {
            if (logging) trace.push({ key: 'logged', status });
            return { status, body, trace, passed, failedAt };
        }

        for (const [index, key] of pipeline.entries()) {
            if (key === 'service') continue;
            passed.push(index);
            trace.push({ key });

            if (key === 'exception') handlesErrors = true;
            if (key === 'logging') logging = true;
            if (key === 'auth' && scenario === 'anonymous') {
                trace.push({ key: 'rejected' });
                return finish(401, '', index);
            }
            if (key === 'endpoint' && scenario !== 'missing') {
                if (!pipeline.includes('service')) {
                    trace.push({ key: 'noService' });
                } else if (scenario === 'error') {
                    trace.push({ key: 'threw' });
                } else {
                    trace.push({ key: 'served' });
                    return finish(200, '[\n  { "id": 1, "name": "Keyboard" },\n  { "id": 2, "name": "Mouse" }\n]', null);
                }
                trace.push({ key: handlesErrors ? 'handled' : 'unhandled' });
                return finish(500, handlesErrors ? 'Something went wrong' : '', index);
            }
        }

        trace.push({ key: 'notFound' });
        return finish(404, '', null);
    }

    function code(pipeline) {
        const lines = ['var builder = WebApplication.CreateBuilder(args);'];
        if (pipeline.includes('service')) lines.push(cards.service.service);
        lines.push('', 'var app = builder.Build();', '');
        pipeline.filter(key => cards[key].code).forEach(key => lines.push(cards[key].code, ''));
        lines.push('app.Run();');
        return lines.join('\n');
    }

    return { cards, run, code };
})();

if (typeof module !== 'undefined') module.exports = FlowlabEngine;
