//
// MapKit enumerations
//
// Author:
//   Miguel de Icaza
//
// Copyright 2009 Novell, Inc.
// Copyright 2014-2016 Xamarin Inc.
//

using CoreGraphics;
using CoreLocation;

#nullable enable

namespace MapKit {

	// NSUInteger -> MKDirectionsTypes.h
	/// <summary>An enumeration whose values specify the routing type for directions requests.</summary>
	/// <remarks>
	///       <para>The <see cref="MapKit.MKDirectionsTransportType" /> used as the <see cref="MapKit.MKDirectionsRequest.TransportType" /> property of a <see cref="MapKit.MKDirectionsRequest" /> must match the values specified in the application's <c>info.plist</c> (see <see cref="MapKit.MKDirections" />).</para>
	///     </remarks>
	[Native]
	[MacCatalyst (13, 1)]
	public enum MKDirectionsTransportType : ulong {
		/// <summary>Routing for automobiles.</summary>
		Automobile = 1 << 0,
		/// <summary>Routing for walking.</summary>
		Walking = 1 << 1,
		/// <summary>Routing for public transport.</summary>
		Transit = 1 << 2,
		/// <summary>Routing for cycling.</summary>
		Cycling = 1 << 3,
		/// <summary>The routing type is not specified.</summary>
		Any = 0x0FFFFFFF,
	}

	// NSUInteger -> MKTypes.h
	/// <summary>The type of map.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MKMapType : ulong {
		/// <summary>Standard cartographic imagery.</summary>
		Standard = 0,
		/// <summary>Photos taken from space.</summary>
		Satellite,
		/// <summary>A combination of satellite and cartographic imagery.</summary>
		Hybrid,
		/// <summary>A flyover using satellite images.</summary>
		SatelliteFlyover,
		/// <summary>A flyover that combines satellite and cartographic imagery.</summary>
		HybridFlyover,
		/// <summary>A muted map that emphasizes developer data.</summary>
		[MacCatalyst (13, 1)]
		MutedStandard,
	}

	// NSUInteger -> MKDistanceFormatter.h
	/// <summary>An enumeration whose values specify the units used with <see cref="MapKit.MKDistanceFormatter" />.</summary>
	[Native]
	[MacCatalyst (13, 1)]
	public enum MKDistanceFormatterUnits : ulong {
		/// <summary>The units depend on the locale.</summary>
		Default,
		/// <summary>Metric units are used.</summary>
		Metric,
		/// <summary>Imperial units are used, with distances in feet and miles.</summary>
		Imperial,
		/// <summary>Imperial units are used, with distances in yards and miles.</summary>
		ImperialWithYards,
	}

	// NSUInteger -> MKDistanceFormatter.h
	/// <summary>An enumeration whose values specify the length of a <see cref="MapKit.MKDistanceFormatter" /> string.</summary>
	[Native]
	[MacCatalyst (13, 1)]
	public enum MKDistanceFormatterUnitStyle : ulong {
		/// <summary>Whether the units are abbreviated depends on the units, the locale and the user interface language.</summary>
		Default = 0,
		/// <summary>The units are abbreviated, for example "km".</summary>
		Abbreviated,
		/// <summary>The units are spelled out, for example "kilometers".</summary>
		Full,
	}

	// NSInteger -> MKMapView.h
	/// <summary>Enumerates the levels at which an overlay can be drawn on a map.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MKOverlayLevel : long {
		/// <summary>The overlay should render above roads, but below labels, points of interest, and annotation views.</summary>
		AboveRoads = 0,
		/// <summary>The overlay should render above all map content except for annotation views.</summary>
		AboveLabels,
	}

	// NSUInteger -> MKTypes.h
	/// <summary>An enumeration whose values represent various errors that can occur with <see cref="MapKit.MKDirections.CalculateDirections" /> and <see cref="MapKit.MKDirections.CalculateETA(MapKit.MKETAHandler)" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	[ErrorDomain ("MKErrorDomain")]
	public enum MKErrorCode : ulong {
		/// <summary>An unknown error occurred.</summary>
		Unknown = 1,
		/// <summary>The request to the server failed.</summary>
		ServerFailure,
		/// <summary>The request was throttled because too many requests were made.</summary>
		LoadingThrottled,
		/// <summary>The placemark couldn't be found.</summary>
		PlacemarkNotFound,
		/// <summary>No directions could be found for the request.</summary>
		DirectionsNotFound,
		/// <summary>The GeoJSON data couldn't be decoded.</summary>
		DecodingFailed,
	}

	// NSUInteger -> MKTypes.h
	/// <summary>An enumeration of valid states for a dragged <see cref="MapKit.MKAnnotationView" />.</summary>
	[NoTV]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MKAnnotationViewDragState : ulong {
		/// <summary>The view isn't being dragged.</summary>
		None,
		/// <summary>Dragging is about to start.</summary>
		Starting,
		/// <summary>The view is being dragged.</summary>
		Dragging,
		/// <summary>Dragging was canceled, and the view should return to its starting position.</summary>
		Canceling,
		/// <summary>Dragging ended, the new coordinate has been set, and the view should return to its resting state.</summary>
		Ending,
	}

	// NSUInteger -> MKTypes.h
	/// <summary>Color for map pins.</summary>
	[NoTV]
	[Native]
	[Deprecated (PlatformName.iOS, 9, 0, message: "Use 'MKPinAnnotationView.PinTintColor' instead.")]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'MKPinAnnotationView.PinTintColor' instead.")]
	[Deprecated (PlatformName.MacOSX, 10, 11, message: "Use 'MKPinAnnotationView.PinTintColor' instead.")]
	public enum MKPinAnnotationColor : ulong {
		/// <summary>A red pin.</summary>
		Red,
		/// <summary>A green pin.</summary>
		Green,
		/// <summary>A purple pin.</summary>
		Purple,
	}

	// NSUInteger -> MKTypes.h
	/// <summary>An enumeration of valid tracking modes.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MKUserTrackingMode : ulong {
		/// <summary>The map doesn't follow the user's location.</summary>
		None,
		/// <summary>The map follows the user's location.</summary>
		Follow,
#if !XAMCORE_5_0 && !(IOS || MACCATALYST)
		/// <summary>The map follows the user's location and heading. This value is only available on iOS and Mac Catalyst.</summary>
		[Obsolete ("This is only available on iOS and MacCatalyst.")]
		FollowWithHeading,
#elif IOS || MACCATALYST
		/// <summary>The map follows the user's location and heading.</summary>
		FollowWithHeading,
#endif
	}

	/// <summary>Enumerates values that control whether search queries, in addition to place results, are included in completion lists.</summary>
	[Native]
	[Deprecated (PlatformName.iOS, 13, 0, message: "Use 'MKLocalSearchCompleterResultType' instead.")]
	[Deprecated (PlatformName.MacOSX, 10, 15, message: "Use 'MKLocalSearchCompleterResultType' instead.")]
	[Deprecated (PlatformName.TvOS, 13, 0, message: "Use 'MKLocalSearchCompleterResultType' instead.")]
	[MacCatalyst (13, 1)]
	[Deprecated (PlatformName.MacCatalyst, 13, 1, message: "Use 'MKLocalSearchCompleterResultType' instead.")]
	public enum MKSearchCompletionFilterType : long {
		/// <summary>Include related search queries in the completion results, in addition to place names.</summary>
		AndQueries = 0,
		/// <summary>Only include place names in the completion results.</summary>
		Only,
	}

	/// <summary>Enumerates collision detection modes.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MKAnnotationViewCollisionMode : long {
		/// <summary>Indicates that the entire frame rectangle should be used for collision detection.</summary>
		Rectangle,
		/// <summary>Indicates that a circle inscribed within the frame rectangle should be used for collision detection.</summary>
		Circle,
		/// <summary>Indicates that no collision detection is done.</summary>
		[TV (14, 0)]
		[iOS (14, 0)]
		[MacCatalyst (14, 0)]
		None,
	}

	/// <summary>Enumerates the alignments of a scale view.</summary>
	[NoMac]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MKScaleViewAlignment : long {
		/// <summary>Aligned to the leading edge.</summary>
		Leading,
		/// <summary>Aligned to the trailing edge.</summary>
		Trailing,
		/// <summary>Aligned to the center.</summary>
		[TV (26, 0), NoMac, iOS (26, 0), MacCatalyst (26, 0)]
		Center,
	}

	/// <summary>Enumerates visibility behavior for marker titles.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum MKFeatureVisibility : long {
		/// <summary>Indicates that the title text is shown or hidden in response to the map state.</summary>
		Adaptive,
		/// <summary>Indicates that the title text is hidden.</summary>
		Hidden,
		/// <summary>Indicates that the title text is always visible.</summary>
		Visible,
	}

	/// <summary>Enumerates the types of results a local search completer can return. Values can be combined.</summary>
	[Flags]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MKLocalSearchCompleterResultType : ulong {
		/// <summary>Addresses.</summary>
		Address = 1 << 0,
		/// <summary>Points of interest.</summary>
		PointOfInterest = 1 << 1,
		/// <summary>Search queries.</summary>
		Query = 1 << 2,
		/// <summary>Physical features, such as mountains or lakes.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		PhysicalFeature = 1 << 3,
	}

	/// <summary>Enumerates the types of results a local search can return. Values can be combined.</summary>
	[Flags]
	[MacCatalyst (13, 1)]
	[Native]
	public enum MKLocalSearchResultType : ulong {
		/// <summary>Addresses.</summary>
		Address = 1 << 0,
		/// <summary>Points of interest.</summary>
		PointOfInterest = 1 << 1,
		/// <summary>Physical features, such as mountains or lakes.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		PhysicalFeature = 1 << 2,
	}

	/// <summary>Enumerates the route preferences for directions.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MKDirectionsRoutePreference : long {
		/// <summary>Any route is acceptable.</summary>
		Any = 0,
		/// <summary>Avoid tolls or highways, depending on which preference this value is assigned to.</summary>
		Avoid,
	}

	/// <summary>Enumerates the types of map features that can be selected. Values can be combined.</summary>
	[Flags]
	[NoMac, iOS (16, 0), MacCatalyst (16, 0), NoTV]
	[Native]
	public enum MKMapFeatureOptions : long {
		/// <summary>Points of interest.</summary>
		PointsOfInterest = 1 << (int) MKMapFeatureType.PointOfInterest,
		/// <summary>Territories, such as countries or states.</summary>
		Territories = 1 << (int) MKMapFeatureType.Territory,
		/// <summary>Physical features, such as mountains or lakes.</summary>
		PhysicalFeatures = 1 << (int) MKMapFeatureType.PhysicalFeature,
	}

	/// <summary>Enumerates the positions of the badge in a Look Around view.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), NoTV]
	[Native]
	public enum MKLookAroundBadgePosition : long {
		/// <summary>The top leading corner.</summary>
		TopLeading = 0,
		/// <summary>The top trailing corner.</summary>
		TopTrailing,
		/// <summary>The bottom trailing corner.</summary>
		BottomTrailing,
	}

	/// <summary>Enumerates the elevation styles of a map.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MKMapElevationStyle : long {
		/// <summary>A flat map.</summary>
		Flat = 0,
		/// <summary>A map with realistic elevation.</summary>
		Realistic,
	}

	/// <summary>Enumerates the types of map features.</summary>
	[NoMac, iOS (16, 0), MacCatalyst (16, 0), NoTV]
	[Native]
	public enum MKMapFeatureType : long {
		/// <summary>A point of interest.</summary>
		PointOfInterest = 0,
		/// <summary>A territory, such as a country or a state.</summary>
		Territory,
		/// <summary>A physical feature, such as a mountain or a lake.</summary>
		PhysicalFeature,
	}

	/// <summary>Enumerates the emphasis styles of a standard map.</summary>
	[iOS (16, 0), MacCatalyst (16, 0), TV (16, 0)]
	[Native]
	public enum MKStandardMapEmphasisStyle : long {
		/// <summary>The default emphasis.</summary>
		Default = 0,
		/// <summary>A muted style that de-emphasizes the map to make overlays stand out.</summary>
		Muted,
	}

	/// <summary>Enumerates the categories of points of interest.</summary>
	[MacCatalyst (13, 1)]
	public enum MKPointOfInterestCategory {

		/// <summary>An airport.</summary>
		[Field ("MKPointOfInterestCategoryAirport")]
		Airport,

		/// <summary>An amusement park.</summary>
		[Field ("MKPointOfInterestCategoryAmusementPark")]
		AmusementPark,

		/// <summary>An aquarium.</summary>
		[Field ("MKPointOfInterestCategoryAquarium")]
		Aquarium,

		/// <summary>An ATM.</summary>
		[Field ("MKPointOfInterestCategoryATM")]
		Atm,

		/// <summary>A bakery.</summary>
		[Field ("MKPointOfInterestCategoryBakery")]
		Bakery,

		/// <summary>A bank.</summary>
		[Field ("MKPointOfInterestCategoryBank")]
		Bank,

		/// <summary>A beach.</summary>
		[Field ("MKPointOfInterestCategoryBeach")]
		Beach,

		/// <summary>A brewery.</summary>
		[Field ("MKPointOfInterestCategoryBrewery")]
		Brewery,

		/// <summary>A cafe.</summary>
		[Field ("MKPointOfInterestCategoryCafe")]
		Cafe,

		/// <summary>A campground.</summary>
		[Field ("MKPointOfInterestCategoryCampground")]
		Campground,

		/// <summary>A car rental location.</summary>
		[Field ("MKPointOfInterestCategoryCarRental")]
		CarRental,

		/// <summary>An electric vehicle charging station.</summary>
		[Field ("MKPointOfInterestCategoryEVCharger")]
		EVCharger,

		/// <summary>A fire station.</summary>
		[Field ("MKPointOfInterestCategoryFireStation")]
		FireStation,

		/// <summary>A fitness center.</summary>
		[Field ("MKPointOfInterestCategoryFitnessCenter")]
		FitnessCenter,

		/// <summary>A food market.</summary>
		[Field ("MKPointOfInterestCategoryFoodMarket")]
		FoodMarket,

		/// <summary>A gas station.</summary>
		[Field ("MKPointOfInterestCategoryGasStation")]
		GasStation,

		/// <summary>A hospital.</summary>
		[Field ("MKPointOfInterestCategoryHospital")]
		Hospital,

		/// <summary>A hotel.</summary>
		[Field ("MKPointOfInterestCategoryHotel")]
		Hotel,

		/// <summary>A laundry.</summary>
		[Field ("MKPointOfInterestCategoryLaundry")]
		Laundry,

		/// <summary>A library.</summary>
		[Field ("MKPointOfInterestCategoryLibrary")]
		Library,

		/// <summary>A marina.</summary>
		[Field ("MKPointOfInterestCategoryMarina")]
		Marina,

		/// <summary>A movie theater.</summary>
		[Field ("MKPointOfInterestCategoryMovieTheater")]
		MovieTheater,

		/// <summary>A museum.</summary>
		[Field ("MKPointOfInterestCategoryMuseum")]
		Museum,

		/// <summary>A national park.</summary>
		[Field ("MKPointOfInterestCategoryNationalPark")]
		NationalPark,

		/// <summary>A nightlife venue.</summary>
		[Field ("MKPointOfInterestCategoryNightlife")]
		Nightlife,

		/// <summary>A park.</summary>
		[Field ("MKPointOfInterestCategoryPark")]
		Park,

		/// <summary>A parking location.</summary>
		[Field ("MKPointOfInterestCategoryParking")]
		Parking,

		/// <summary>A pharmacy.</summary>
		[Field ("MKPointOfInterestCategoryPharmacy")]
		Pharmacy,

		/// <summary>A police station.</summary>
		[Field ("MKPointOfInterestCategoryPolice")]
		Police,

		/// <summary>A post office.</summary>
		[Field ("MKPointOfInterestCategoryPostOffice")]
		PostOffice,

		/// <summary>A public transport stop or station.</summary>
		[Field ("MKPointOfInterestCategoryPublicTransport")]
		PublicTransport,

		/// <summary>A restaurant.</summary>
		[Field ("MKPointOfInterestCategoryRestaurant")]
		Restaurant,

		/// <summary>A restroom.</summary>
		[Field ("MKPointOfInterestCategoryRestroom")]
		Restroom,

		/// <summary>A school.</summary>
		[Field ("MKPointOfInterestCategorySchool")]
		School,

		/// <summary>A stadium.</summary>
		[Field ("MKPointOfInterestCategoryStadium")]
		Stadium,

		/// <summary>A store.</summary>
		[Field ("MKPointOfInterestCategoryStore")]
		Store,

		/// <summary>A theater.</summary>
		[Field ("MKPointOfInterestCategoryTheater")]
		Theater,

		/// <summary>A university.</summary>
		[Field ("MKPointOfInterestCategoryUniversity")]
		University,

		/// <summary>A winery.</summary>
		[Field ("MKPointOfInterestCategoryWinery")]
		Winery,

		/// <summary>A zoo.</summary>
		[Field ("MKPointOfInterestCategoryZoo")]
		Zoo,

		/// <summary>An animal service, such as a veterinarian.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryAnimalService")]
		AnimalService,

		/// <summary>An automotive repair shop.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryAutomotiveRepair")]
		AutomotiveRepair,

		/// <summary>A baseball field.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryBaseball")]
		Baseball,

		/// <summary>A basketball court.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryBasketball")]
		Basketball,

		/// <summary>A beauty salon or shop.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryBeauty")]
		Beauty,

		/// <summary>A bowling alley.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryBowling")]
		Bowling,

		/// <summary>A castle.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryCastle")]
		Castle,

		/// <summary>A convention center.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryConventionCenter")]
		ConventionCenter,

		/// <summary>A distillery.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryDistillery")]
		Distillery,

		/// <summary>A fairground.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryFairground")]
		Fairground,

		/// <summary>A fishing spot.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryFishing")]
		Fishing,

		/// <summary>A fortress.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryFortress")]
		Fortress,

		/// <summary>A golf course.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryGolf")]
		Golf,

		/// <summary>A go-kart track.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryGoKart")]
		GoKart,

		/// <summary>A hiking trail.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryHiking")]
		Hiking,

		/// <summary>A kayaking spot.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryKayaking")]
		Kayaking,

		/// <summary>A landmark.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryLandmark")]
		Landmark,

		/// <summary>A mailbox.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryMailbox")]
		Mailbox,

		/// <summary>A mini golf course.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryMiniGolf")]
		MiniGolf,

		/// <summary>A music venue.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryMusicVenue")]
		MusicVenue,

		/// <summary>A national monument.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryNationalMonument")]
		NationalMonument,

		/// <summary>A planetarium.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryPlanetarium")]
		Planetarium,

		/// <summary>A rock climbing spot.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryRockClimbing")]
		RockClimbing,

		/// <summary>An RV park.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryRVPark")]
		RVPark,

		/// <summary>A skate park.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategorySkatePark")]
		SkatePark,

		/// <summary>A skating rink.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategorySkating")]
		Skating,

		/// <summary>A skiing location.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategorySkiing")]
		Skiing,

		/// <summary>A soccer field.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategorySoccer")]
		Soccer,

		/// <summary>A spa.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategorySpa")]
		Spa,

		/// <summary>A surfing spot.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategorySurfing")]
		Surfing,

		/// <summary>A swimming location.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategorySwimming")]
		Swimming,

		/// <summary>A tennis court.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryTennis")]
		Tennis,

		/// <summary>A volleyball court.</summary>
		[TV (18, 0), Mac (15, 0), iOS (18, 0), MacCatalyst (18, 0)]
		[Field ("MKPointOfInterestCategoryVolleyball")]
		Volleyball,

		/// <summary>An airport terminal.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryAirportTerminal")]
		AirportTerminal,

		/// <summary>A car dealership.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryAutomotiveDealership")]
		AutomotiveDealership,

		/// <summary>A commercial vehicle dealership.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryCommercialVehicleDealership")]
		CommercialVehicleDealership,

		/// <summary>An information booth.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryInformationBooth")]
		InformationBooth,

		/// <summary>A motorbike dealership.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryMotorbikeDealership")]
		MotorbikeDealership,

		/// <summary>A picnic area.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryPicnicArea")]
		PicnicArea,

		/// <summary>A ranger station.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryRangerStation")]
		RangerStation,

		/// <summary>A rest area.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryRestArea")]
		RestArea,

		/// <summary>A scenic view.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryScenicView")]
		ScenicView,

		/// <summary>A ticket office.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryTicketOffice")]
		TicketOffice,

		/// <summary>A visitor center.</summary>
		[TV (27, 0), Mac (27, 0), iOS (27, 0), MacCatalyst (27, 0)]
		[Field ("MKPointOfInterestCategoryVisitorCenter")]
		VisitorCenter,
	}
}
