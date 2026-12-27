#region LICENSE

// Copyright 2026 wjybxx(845740757@qq.com)
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

#endregion

using System.Text;
using NUnit.Framework;
using Wjybxx.Commons;

namespace Commons.Tests.Core;

/// <summary>
/// 测试索引区间相关的字符串工具
/// </summary>
public class ObjectUtilTest
{
    /// <summary>长度10，下标0-9</summary>
    private const string Source = "abcdefghij";

    #region Substring2

    /// <summary>
    /// 回归测试：Substring2的四种区间模式
    /// </summary>
    [Test]
    public void TestSubstring2() {
        Assert.AreEqual("bcdef", Source.Substring2(1, 6)); // [1, 6)

        Assert.AreEqual("bcdef", Source.Substring2(1, 5, RangeMode.Closed)); // [1, 5]
        Assert.AreEqual("cde", Source.Substring2(1, 5, RangeMode.Open)); // (1, 5)
        Assert.AreEqual("bcde", Source.Substring2(1, 5, RangeMode.LeftClosed)); // [1, 5)
        Assert.AreEqual("cdef", Source.Substring2(1, 5, RangeMode.LeftOpen)); // (1, 5]
    }

    [Test]
    public void TestSubstring2Boundary() {
        // 整个字符串
        Assert.AreEqual(Source, Source.Substring2(0, Source.Length - 1, RangeMode.Closed));
        Assert.AreEqual(Source, Source.Substring2(0, Source.Length, RangeMode.LeftClosed));
        // 去掉首尾元素
        Assert.AreEqual("bcdefghi", Source.Substring2(0, Source.Length - 1, RangeMode.Open));
        Assert.AreEqual("bcdefghij", Source.Substring2(0, Source.Length - 1, RangeMode.LeftOpen));
        // 末尾元素
        Assert.AreEqual("j", Source.Substring2(Source.Length - 1, Source.Length - 1, RangeMode.Closed));
        Assert.AreEqual("j", Source.Substring2(Source.Length - 1, Source.Length, RangeMode.LeftClosed));
        Assert.AreEqual("j", Source.Substring2(Source.Length - 2, Source.Length - 1, RangeMode.LeftOpen));
    }

    [Test]
    public void TestSubstring2EmptyRange() {
        // 空区间
        Assert.AreEqual("", Source.Substring2(3, 3, RangeMode.Open));
        Assert.AreEqual("", Source.Substring2(2, 3, RangeMode.Open));
        Assert.AreEqual("", Source.Substring2(3, 3, RangeMode.LeftClosed));
        // 仅一个元素
        Assert.AreEqual("d", Source.Substring2(3, 3, RangeMode.Closed));
        Assert.AreEqual("d", Source.Substring2(2, 3, RangeMode.LeftOpen));

        // 逆向区间抛异常
        Assert.Throws<ArgumentOutOfRangeException>(() => Source.Substring2(5, 2, RangeMode.Closed));
        Assert.Throws<ArgumentOutOfRangeException>(() => Source.Substring2(5, 2, RangeMode.Open));
        Assert.Throws<ArgumentOutOfRangeException>(() => Source.Substring2(5, 2, RangeMode.LeftClosed));
        Assert.Throws<ArgumentOutOfRangeException>(() => Source.Substring2(5, 2, RangeMode.LeftOpen));
        // 非法mode
        Assert.Throws<ArgumentOutOfRangeException>(() => Source.Substring2(0, 1, (RangeMode)4));
    }

    #endregion

    #region Append2

    /// <summary>
    /// 回归测试：Append2的四种区间模式
    /// </summary>
    [Test]
    public void TestAppend2() {
        Assert.AreEqual("bcdef", new StringBuilder().Append2(Source, 1, 6).ToString()); // [1, 6)

        Assert.AreEqual("bcdef", Append2(RangeMode.Closed, 1, 5)); // [1, 5]
        Assert.AreEqual("cde", Append2(RangeMode.Open, 1, 5)); // (1, 5)
        Assert.AreEqual("bcde", Append2(RangeMode.LeftClosed, 1, 5)); // [1, 5)
        Assert.AreEqual("cdef", Append2(RangeMode.LeftOpen, 1, 5)); // (1, 5]
    }

    [Test]
    public void TestAppend2Boundary() {
        // 整个字符串
        Assert.AreEqual(Source, Append2(RangeMode.Closed, 0, Source.Length - 1));
        Assert.AreEqual(Source, Append2(RangeMode.LeftClosed, 0, Source.Length));
        // 去掉首尾元素
        Assert.AreEqual("bcdefghi", Append2(RangeMode.Open, 0, Source.Length - 1));
        Assert.AreEqual("bcdefghij", Append2(RangeMode.LeftOpen, 0, Source.Length - 1));
        // 末尾元素
        Assert.AreEqual("j", Append2(RangeMode.Closed, Source.Length - 1, Source.Length - 1));
        Assert.AreEqual("j", Append2(RangeMode.LeftClosed, Source.Length - 1, Source.Length));
        Assert.AreEqual("j", Append2(RangeMode.LeftOpen, Source.Length - 2, Source.Length - 1));
    }

    [Test]
    public void TestAppend2EmptyRange() {
        // 空区间不追加任何字符，且不影响已有内容
        Assert.AreEqual("", Append2(RangeMode.Open, 3, 3));
        Assert.AreEqual("", Append2(RangeMode.Open, 2, 3));
        Assert.AreEqual("", Append2(RangeMode.LeftClosed, 3, 3));
        Assert.AreEqual("xy", new StringBuilder("xy").Append2(Source, 3, 3, RangeMode.Open).ToString());
        // 仅一个元素
        Assert.AreEqual("d", Append2(RangeMode.Closed, 3, 3));
        Assert.AreEqual("d", Append2(RangeMode.LeftOpen, 2, 3));

        // 逆向区间抛异常
        Assert.Throws<ArgumentOutOfRangeException>(() => Append2(RangeMode.Closed, 5, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Append2(RangeMode.Open, 5, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Append2(RangeMode.LeftClosed, 5, 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => Append2(RangeMode.LeftOpen, 5, 2));
        // 非法mode
        Assert.Throws<ArgumentOutOfRangeException>(() => Append2((RangeMode)4, 0, 1));
    }

    private static string Append2(RangeMode mode, int start, int end) {
        return new StringBuilder().Append2(Source, start, end, mode).ToString();
    }

    #endregion
}
