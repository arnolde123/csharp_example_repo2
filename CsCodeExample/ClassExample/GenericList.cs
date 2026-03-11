namespace CsCodeExample
{
    /// <summary>
    /// Interface for initializing an object with an array of objects.
    /// </summary>
    public interface InitInterface
    {
        /// <summary>
        /// Initializes the implementing object using the provided array.
        /// </summary>
        /// <param name="array">An array of objects used for initialization.</param>
        void Init(object[] array);
    }

    /// <summary>
    /// A generic class that operates on types implementing the <see cref="InitInterface"/>.
    /// </summary>
    /// <typeparam name="T">The type of objects that implement <see cref="InitInterface"/>.</typeparam>
    public class GenericTest<T> where T : InitInterface, new()
    {
        /// <summary>
        /// Runs the generic test by creating a list of type <typeparamref name="T"/> and initializing an instance.
        /// </summary>
        /// <returns>A list of initialized objects of type <typeparamref name="T"/>.</returns>
        public static List<T> Run()
        {
            List<T> list = new List<T>();
            var t = new T();
            t.Init(new object[2]);
            list.Add(t);
            return list;
        }
    }

    /// <summary>
    /// A class that implements <see cref="InitInterface"/> and contains an integer property.
    /// </summary>
    public class A : InitInterface
    {
        /// <summary>
        /// Gets or sets the integer value.
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// Initializes the instance by setting the property <see cref="X"/> from the provided array.
        /// </summary>
        /// <param name="array">An array of objects used for initialization.</param>
        public void Init(object[] array)
        {
            X = (int)array[0];
        }
    }

    /// <summary>
    /// A class that implements <see cref="InitInterface"/> and contains a double property.
    /// </summary>
    public class B : InitInterface
    {
        /// <summary>
        /// Gets or sets the double value.
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// Initializes the instance by setting the property <see cref="Y"/> from the provided array.
        /// </summary>
        /// <param name="array">An array of objects used for initialization.</param>
        public void Init(object[] array)
        {
            Y = (double)array[0];
        }
    }
}