
/* Iståke Locations API */

using System;
using UnityEngine.Events;

namespace Istaake.Locations {

    /// <summary>
    /// Serializable version of Unity Events with a single Location argument, visible in the Unity inspector. 
    /// </summary>
    [Serializable] class LocationEvent : UnityEvent<Location> { }

    /// <summary>
    /// Serializable version of Unity Events with a single Country argument, visible in the Unity inspector.
    /// </summary>
    [Serializable] class CountryEvent : UnityEvent<Country> { }

}// namespace Istaake.Locations
