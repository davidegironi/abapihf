#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using Microsoft.CSharp;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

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
            CSharpCodeProvider cSharpCodeProvider = new CSharpCodeProvider();
            CompilerParameters compilerParameters = new CompilerParameters();

            //Load all assemblies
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

            CompilerResults compilerResults = cSharpCodeProvider.CompileAssemblyFromSource(compilerParameters, command);
            if (compilerResults.Errors.Count > 0)
                return null;
            object o = compilerResults.CompiledAssembly.CreateInstance("ExpressionCodeEvaler.ExpressionCodeEvaler");
            Type t = o.GetType();
            MethodInfo methodInfo = t.GetMethod("EvalExpression");

            Expression<Func<T, bool>> ret = (Expression<Func<T, bool>>)methodInfo.Invoke(o, null);
            return ret;
        }

        /// <summary>
        /// Evaluate an order selector
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="orderselector"></param>
        /// <returns></returns>
        public static Expression<Func<T, object>> EvalOrderSelector<T>(string orderselector)
            where T : class
        {
            CSharpCodeProvider cSharpCodeProvider = new CSharpCodeProvider();
            CompilerParameters compilerParameters = new CompilerParameters();

            //Load all assemblies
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

            string command = @"
using System;
using System.Linq.Expressions;
namespace OrderSelectorCodeEvaler
{
    public class OrderSelectorCodeEvaler
    {
        public Expression<Func<" + typeof(T).FullName + @", object>> EvalOrderSelector()
        {
            Expression<Func<" + typeof(T).FullName + @", object>> ret = r => r." + orderselector + @";
            return ret;
        }
    }
}";

            CompilerResults compilerResults = cSharpCodeProvider.CompileAssemblyFromSource(compilerParameters, command);
            if (compilerResults.Errors.Count > 0)
                return null;
            object o = compilerResults.CompiledAssembly.CreateInstance("OrderSelectorCodeEvaler.OrderSelectorCodeEvaler");
            Type t = o.GetType();
            MethodInfo methodInfo = t.GetMethod("EvalOrderSelector");

            Expression<Func<T, object>> ret = (Expression<Func<T, object>>)methodInfo.Invoke(o, null);
            return ret;
        }
    }
}
