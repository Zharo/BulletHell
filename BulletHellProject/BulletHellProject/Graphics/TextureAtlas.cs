using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;


namespace BulletHellProject.Graphics
{
    /// <summary>
    /// Class containing all the elements of a given sprite sheet
    /// </summary>
    internal class TextureAtlas
    {
        private Dictionary<string, TextureRegion> _regions;
        public Texture2D Texture { get; set; }

        /// <summary>
        /// Creates a new texture atlas.
        /// </summary>
        public TextureAtlas()
        {
            _regions = new Dictionary<string, TextureRegion>();
        }

        /// <summary>
        /// Creates a new texture atlas instance using the given texture.
        /// </summary>
        /// <param name="texture">The source texture represented by the texture atlas.</param>
        public TextureAtlas(Texture2D texture)
        {
            Texture = texture;
            _regions = new Dictionary<string, TextureRegion>();
        }

        /// <summary>
        /// Adds region to the regions dictionnary
        /// </summary>
        /// <param name="name"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public void AddRegion(string name, int x, int y, int width, int height)
        {
            TextureRegion region = new TextureRegion(Texture, x, y, width, height);
            _regions.Add(name, region);
        }

        /// <summary>
        /// Removes the given region from the regions dictionnary
        /// </summary>
        /// <param name="name"></param>
        public void RemoveRegion(string name)
        {
            _regions.Remove(name);
        }

        /// <summary>
        /// Get a region from the region dictionnary
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public TextureRegion GetRegion(string name)
        {
            return _regions[name];
        }

        /// <summary>
        /// Returns a sprite based on the region labeled "name"
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public Sprite CreateSprite(string name)
        {
            TextureRegion region = GetRegion(name);
            return new Sprite(region);
        }

        /// <summary>
        /// Creates a TextureAtlas from a Xml formatted file
        /// </summary>
        /// <param name="xmlFile"></param>
        /// <returns></returns>
        public static TextureAtlas FromXmlFile(ContentManager manager, string xmlFileName)
        {
            TextureAtlas textureAtlas = new TextureAtlas();

            // The xml file will be stored in a ContentManager thus we have to find it at its root
            string filePath = Path.Combine(manager.RootDirectory, xmlFileName);

            // We proceed to read the xml file
            using (Stream stream = TitleContainer.OpenStream(filePath))
            {
                using (XmlReader reader = XmlReader.Create(stream))
                {
                    XDocument document = XDocument.Load(reader);
                    XElement root = document.Root;

                    // The <Texture> element contains the sprite sheet file, we read it
                    string texturePath = root.Element("texture").Value;
                    textureAtlas.Texture = manager.Load<Texture2D>(texturePath);

                    // The <Regions> contain multiple <region> with parameters name, x, y, width and height
                    // We create a region for each
                    var regions = root.Element("regions")?.Elements("region");

                    if(regions != null)
                    {
                        foreach (var region in regions)
                        {
                            string name = region.Attribute("name")?.Value;
                            int x = int.Parse(region.Attribute("x")?.Value ?? "0");
                            int y = int.Parse(region.Attribute("y")?.Value ?? "0");
                            int width = int.Parse(region.Attribute("width")?.Value ?? "0");
                            int height = int.Parse(region.Attribute("height")?.Value ?? "0");

                            if(!string.IsNullOrEmpty(name))
                                textureAtlas.AddRegion(name, x, y, width, height);
                        }
                    }
                }
            }
            return textureAtlas;
        }
    }
}
