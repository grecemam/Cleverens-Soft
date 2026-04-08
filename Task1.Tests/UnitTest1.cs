using Microsoft.VisualStudio.TestTools.UnitTesting;
using Task1;


namespace Task1.Tests
{
    [TestClass]
    public class CompressionTests
    {

        [TestMethod]
        public void Compress_NormalString_ReturnsCompressed()
        {
            string input = "aaabbcccdde";
            string expected = "a3b2c3d2e";

            string result = Program.Compress(input);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Compress_AllSingleLetters_ReturnsSameString()
        {
            string input = "abcdef";
            string expected = "abcdef";

            string result = Program.Compress(input);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Compress_SingleCharacter_ReturnsSameCharacter()
        {
            string input = "a";
            string expected = "a";

            string result = Program.Compress(input);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Compress_AllSameCharacters_ReturnsLetterWithCount()
        {
            string input = "aaaaa";
            string expected = "a5";

            string result = Program.Compress(input);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Compress_TwoCharacters_ReturnsLetterWithCount2()
        {
            string input = "bb";
            string expected = "b2";

            string result = Program.Compress(input);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Compress_EmptyString_ReturnsEmptyString()
        {
            string input = "";
            string expected = "";

            string result = Program.Compress(input);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Decompress_NormalString_ReturnsOriginal()
        {
            string input = "a3b2c3d2e";
            string expected = "aaabbcccdde";

            string result = Program.Decompress(input);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Decompress_WithoutNumbers_ReturnsSameString()
        {
            string input = "abcdef";
            string expected = "abcdef";

            string result = Program.Decompress(input);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Decompress_WithMultiDigitNumber_ReturnsCorrectCount()
        {
            string input = "a12b3";
            string expected = new string('a', 12) + "bbb";

            string result = Program.Decompress(input);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Decompress_SingleCharacter_ReturnsSameCharacter()
        {
            string input = "z";
            string expected = "z";

            string result = Program.Decompress(input);

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void Decompress_EmptyString_ReturnsEmptyString()
        {
            string input = "";
            string expected = "";

            string result = Program.Decompress(input);

            Assert.AreEqual(expected, result);
        }


        [TestMethod]
        public void CompressThenDecompress_RoundTrip_ReturnsOriginal()
        {
            string original = "aaabbcccdde";

            string compressed = Program.Compress(original);
            string decompressed = Program.Decompress(compressed);

            Assert.AreEqual(original, decompressed);
        }

        [TestMethod]
        public void CompressThenDecompress_RandomStrings_ReturnsOriginal()
        {
            string[] testStrings = new[]
            {
                "a",
                "aa",
                "aaa",
                "ab",
                "aab",
                "abb",
                "abcabc",
                "aaaabbbcccddddeeeee",
                "abcdefghijklmnopqrstuvwxyz"
            };

            foreach (var original in testStrings)
            {
                string compressed = Program.Compress(original);
                string decompressed = Program.Decompress(compressed);
                Assert.AreEqual(original, decompressed);
            }
        }

        [TestMethod]
        public void IsAllLowerCaseLatin_ValidString_ReturnsTrue()
        {
            Assert.IsTrue(Program.IsAllLowerCaseLatin("abcdef"));
            Assert.IsTrue(Program.IsAllLowerCaseLatin("a"));
            Assert.IsTrue(Program.IsAllLowerCaseLatin("zzzzz"));
            Assert.IsTrue(Program.IsAllLowerCaseLatin("abcdefghijklmnopqrstuvwxyz"));
        }

        [TestMethod]
        public void IsAllLowerCaseLatin_InvalidString_ReturnsFalse()
        {
            Assert.IsFalse(Program.IsAllLowerCaseLatin("Abcdef"));
            Assert.IsFalse(Program.IsAllLowerCaseLatin("abc123"));
            Assert.IsFalse(Program.IsAllLowerCaseLatin(""));        
            Assert.IsFalse(Program.IsAllLowerCaseLatin("abc def")); 
            Assert.IsFalse(Program.IsAllLowerCaseLatin("abc@"));      
            Assert.IsFalse(Program.IsAllLowerCaseLatin("ABC"));       
        }

        [TestMethod]
        public void IsValidCompressedFormat_ValidStrings_ReturnsTrue()
        {
            Assert.IsTrue(Program.IsValidCompressedFormat("a3b2c3d2e"));
            Assert.IsTrue(Program.IsValidCompressedFormat("abc"));
            Assert.IsTrue(Program.IsValidCompressedFormat("a15b3"));
            Assert.IsTrue(Program.IsValidCompressedFormat("z"));
            Assert.IsTrue(Program.IsValidCompressedFormat("a2b2c2"));
            Assert.IsTrue(Program.IsValidCompressedFormat("a10b20c30"));
        }

        [TestMethod]
        public void IsValidCompressedFormat_InvalidStrings_ReturnsFalse()
        {
            Assert.IsFalse(Program.IsValidCompressedFormat("aaabbb"));
            Assert.IsFalse(Program.IsValidCompressedFormat("a1b3")); 
            Assert.IsFalse(Program.IsValidCompressedFormat("a0b3"));
            Assert.IsFalse(Program.IsValidCompressedFormat("")); 
            Assert.IsFalse(Program.IsValidCompressedFormat("a2b2c2a")); 
            Assert.IsFalse(Program.IsValidCompressedFormat("a2b2c2A")); 
            Assert.IsFalse(Program.IsValidCompressedFormat("a2b2c2!"));
            Assert.IsFalse(Program.IsValidCompressedFormat("a2b2c2 ")); 
        }
    }

    [TestClass]
    public class DataDrivenTests
    {
        [TestMethod]
        [DataRow("aaabbcccdde", "a3b2c3d2e")]
        [DataRow("abc", "abc")]
        [DataRow("a", "a")]
        [DataRow("aaaa", "a4")]
        [DataRow("aabb", "a2b2")]
        [DataRow("aaabbbccc", "a3b3c3")]
        [DataRow("abcdd", "abcd2")]
        public void Compress_VariousInputs_ReturnsExpected(string input, string expected)
        {
            string result = Program.Compress(input);
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        [DataRow("a3b2c3d2e", "aaabbcccdde")]
        [DataRow("abc", "abc")]
        [DataRow("a", "a")]
        [DataRow("a4", "aaaa")]
        [DataRow("a2b2", "aabb")]
        [DataRow("a3b3c3", "aaabbbccc")]
        [DataRow("a10", "aaaaaaaaaa")]
        [DataRow("z5a3", "zzzzzaaa")]
        public void Decompress_VariousInputs_ReturnsExpected(string input, string expected)
        {
            string result = Program.Decompress(input);
            Assert.AreEqual(expected, result);
        }
    }
}