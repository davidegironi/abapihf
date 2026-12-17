#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;
using Microsoft.CSharp;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
#if !NETFRAMEWORK
using System.IO;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
#endif

namespace AB.API.HF.ABAPIHelpers
{
    public static class ABAPIDataExpressionHelper
    {
        /// <summary>
        /// Evaluate an expression
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static Expression<Func<T, bool>> EvalExpression<T>(string expression)
            where T : class
        {
            string command = @"
using System;
using System.Linq.Expressions;
namespace ExpressionCodeEvaler
{
    public class ExpressionCodeEvaler
    {
        public Expression<Func<" + typeof(T).FullName + @", bool>> EvalExpression()
        {
            Expression<Func<" + typeof(T).FullName + @", bool>> ret = " + expression + @";
            return ret;
        }
    }
}";

            Assembly compiledAssembly = CompileAssembly(command);
            if (compiledAssembly == null)
                return null;
            object o = compiledAssembly.CreateInstance("ExpressionCodeEvaler.ExpressionCodeEvaler");
            Type t = o.GetType();
            MethodInfo methodInfo = t.GetMethod("EvalExpression");

            Expression<Func<T, bool>> ret = (Expression<Func<T, bool>>)methodInfo.Invoke(o, null);
            return ret;
        }

        /// <summary>
        /// Evaluate order on repository
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="M"></typeparam>
        /// <param name="dataRepository"></param>
        /// <param name="orderby"></param>
        /// <returns></returns>
        public static IGenericDataOrder<T> EvalOrder<T, M>(IGenericDataRepository<T, M> dataRepository, GenericDataControllerRequestResponse<T>.PostListRequest.OrderBy[] orderby)
            where T : class
            where M : class
        {
            string command = @"
using AB.Data.Model;
namespace OrderCodeEvaler
{
    public class OrderCodeEvaler
    {
        public IGenericDataOrder<" + typeof(T).FullName + @"> EvalOrder(IGenericDataRepository<" + typeof(T).FullName + @", " + typeof(M).FullName + @"> dataRepository)
        {
            IGenericDataOrder<" + typeof(T).FullName + @"> order = null;
";
            bool firstorder = true;
            foreach (GenericDataControllerRequestResponse<T>.PostListRequest.OrderBy order in orderby)
            {
                if (!String.IsNullOrEmpty(order.selector))
                {
                    if (firstorder)
                    {
                        firstorder = false;
                        if (order.order == GenericDataControllerRequestResponse<T>.PostListRequest.OrderBy.Order.A)
                            command += @"order = dataRepository.OrderBy(r => r." + order.selector + @");
 ";
                        else
                            command += @"order = dataRepository.OrderByDescending(r => r." + order.selector + @");
";
                    }
                    else
                    {
                        if (order.order == GenericDataControllerRequestResponse<T>.PostListRequest.OrderBy.Order.A)
                            command += @"order = order.ThenBy(r => r." + order.selector + @");
";
                        else
                            command += @"order = order.ThenByDescending(r => r." + order.selector + @"
);";
                    }
                }
            }
            command += @"
            return order;
        }
    }
}
";

            Assembly compiledAssembly = CompileAssembly(command);
            if (compiledAssembly == null)
                return null;
            object o = compiledAssembly.CreateInstance("OrderCodeEvaler.OrderCodeEvaler");
            Type t = o.GetType();
            object[] parameters = new object[] { dataRepository };
            MethodInfo methodInfo = t.GetMethod("EvalOrder");
            IGenericDataOrder<T> ret = (IGenericDataOrder<T>)methodInfo.Invoke(o, parameters);
            return ret;
        }

        /// <summary>
        /// Compile an assembly from source code
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        private static Assembly CompileAssembly(string source)
        {
#if NETFRAMEWORK
            CSharpCodeProvider cSharpCodeProvider = new CSharpCodeProvider();
            CompilerParameters compilerParameters = new CompilerParameters();

            List<string> loadedAssemblies = new List<string>();
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    if (!loadedAssemblies.Contains(assembly.GetName().Name))
                    {
                        loadedAssemblies.Add(assembly.GetName().Name);
                        compilerParameters.ReferencedAssemblies.Add(assembly.Location);
                    }
                }
                catch
                { }
            }

            compilerParameters.CompilerOptions = "/t:library";
            compilerParameters.GenerateInMemory = true;
            CompilerResults compilerResults = cSharpCodeProvider.CompileAssemblyFromSource(compilerParameters, source);
            return compilerResults.Errors.Count == 0 ? compilerResults.CompiledAssembly : null;
#else
            List<MetadataReference> references = new List<MetadataReference>();
            HashSet<string> loadedAssemblies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string trustedPlatformAssemblies = AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string;
            if (!String.IsNullOrEmpty(trustedPlatformAssemblies))
            {
                foreach (string assemblyLocation in trustedPlatformAssemblies.Split(Path.PathSeparator))
                {
                    try
                    {
                        if (loadedAssemblies.Add(Path.GetFullPath(assemblyLocation)))
                            references.Add(MetadataReference.CreateFromFile(assemblyLocation));
                    }
                    catch
                    { }
                }
            }

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    string assemblyLocation = assembly.Location;
                    if (!String.IsNullOrEmpty(assemblyLocation) && loadedAssemblies.Add(Path.GetFullPath(assemblyLocation)))
                    {
                        references.Add(MetadataReference.CreateFromFile(assemblyLocation));
                    }
                }
                catch
                { }
            }

            CSharpCompilation compilation = CSharpCompilation.Create(
                "ExpressionCodeEvaler" + Guid.NewGuid().ToString("N"),
                new[] { CSharpSyntaxTree.ParseText(source) },
                references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

            using (MemoryStream assemblyStream = new MemoryStream())
            {
                EmitResult result = compilation.Emit(assemblyStream);
                if (!result.Success)
                    return null;

                assemblyStream.Position = 0;
                return AssemblyLoadContext.Default.LoadFromStream(assemblyStream);
            }
#endif
        }
    }
}
