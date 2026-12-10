//
// Permission is hereby granted, free of charge, to any person obtaining
// a copy of this software and associated documentation files (the
// "Software"), to deal in the Software without restriction, including
// without limitation the rights to use, copy, modify, merge, publish,
// distribute, sublicense, and/or sell copies of the Software, and to
// permit persons to whom the Software is furnished to do so, subject to
// the following conditions:
// 
// The above copyright notice and this permission notice shall be
// included in all copies or substantial portions of the Software.
// 
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
// EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF
// MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND
// NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE
// LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION
// OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION
// WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
//
// Copyright 2011-2014 Xamarin Inc.

#nullable enable

namespace CoreData {

	// NUInteger -> NSEntityMapping.h
	/// <summary>Enumerates specific types of entity mapping.</summary>
	[Native]
	public enum NSEntityMappingType : ulong {
		/// <summary>The mapping type is undefined.</summary>
		Undefined = 0x00,
		/// <summary>The developer handles the creation of destination instances.</summary>
		Custom = 0x01,
		/// <summary>The entity is new in the destination.</summary>
		Add = 0x02,
		/// <summary>The source instances aren't mapped to the destination.</summary>
		Remove = 0x03,
		/// <summary>The instances are migrated as-is.</summary>
		Copy = 0x04,
		/// <summary>The entity exists in both the source and the destination, and is mapped.</summary>
		Transform = 0x05,
	}

	// NUInteger -> NSAttributeDescription.h
	/// <summary>Enumerates the value types of a <see cref="CoreData.NSAttributeDescription" />.</summary>
	[Native]
	public enum NSAttributeType : ulong {
		/// <summary>Indicates an undefined type.</summary>
		Undefined = 0,
		/// <summary>Indicates a signed 16-bit integer.</summary>
		Integer16 = 100,
		/// <summary>Indicates a signed 32-bit integer.</summary>
		Integer32 = 200,
		/// <summary>Indicates a signed 64-bit integer.</summary>
		Integer64 = 300,
		/// <summary>Indicates an NSDecimalNumber.</summary>
		Decimal = 400,
		/// <summary>Indicates a double.</summary>
		Double = 500,
		/// <summary>Indicates a float.</summary>
		Float = 600,
		/// <summary>Indicates an NSString.</summary>
		String = 700,
		/// <summary>Indicates a Boolean value.</summary>
		Boolean = 800,
		/// <summary>Indicates an NSDate.</summary>
		Date = 900,
		/// <summary>Indicates NSData.</summary>
		Binary = 1000,
		/// <summary>Indicates a UUID.</summary>
		[MacCatalyst (13, 1)]
		Uuid = 1100,
		/// <summary>Indicates a URI.</summary>
		[MacCatalyst (13, 1)]
		Uri = 1200,
		/// <summary>Indicates a type with an available transformer.</summary>
		Transformable = 1800,
		/// <summary>Indicates an Object ID.</summary>
		ObjectID = 2000,
		/// <summary>Indicates a composite attribute, which groups other attributes.</summary>
		[TV (17, 0), iOS (17, 0), MacCatalyst (17, 0)]
		CompositeAttributeType = 2100,
	}

	// NUInteger -> NSFetchRequest.h
	/// <summary>Enumerates possible result types from a fetch.</summary>
	[Flags]
	[Native]
	public enum NSFetchRequestResultType : ulong {
		/// <summary>The fetch request returns managed objects.</summary>
		ManagedObject = 0x00,
		/// <summary>The fetch request returns managed object IDs.</summary>
		ManagedObjectID = 0x01,
		/// <summary>The fetch request returns dictionaries.</summary>
		DictionaryResultType = 0x02,
		/// <summary>The fetch request returns the number of objects that match the request.</summary>
		NSCountResultType = 0x04,
	}

	// NUInteger -> NSRelationshipDescription.h
	/// <summary>An enumeration whose values specify cascade options after deletion of an object.</summary>
	[Native]
	public enum NSDeleteRule : ulong {
		/// <summary>Nothing happens to the related objects.</summary>
		NoAction,
		/// <summary>The related objects stop referencing the deleted object in their inverse relationship.</summary>
		Nullify,
		/// <summary>The related objects are deleted too.</summary>
		Cascade,
		/// <summary>The object isn't deleted if it has any related objects.</summary>
		Deny,
	}

	// NUInteger -> NSPersistentStoreRequest.h
	/// <summary>Constants defining the types of a fetch request.</summary>
	[Native]
	public enum NSPersistentStoreRequestType : ulong {
		/// <summary>Indicates that the fetch request was for retrieving objects.</summary>
		Fetch = 1,
		/// <summary>Indicates that the fetch request was to save managed objects.</summary>
		Save,
		/// <summary>Indicates that the persistent store request inserts objects in a batch.</summary>
		[MacCatalyst (13, 1)]
		BatchInsert = 5,
		/// <summary>Indicates that the fetch request was for a batch update.</summary>
		BatchUpdate = 6,
		/// <summary>Indicates that the fetch request was for a batch delete.</summary>
		BatchDelete = 7,
	}

	// NUInteger -> NSManagedObjectContext.h
	/// <summary>Enumerates types of concurrency patterns that can be used by a <see cref="CoreData.NSManagedObjectContext" />.</summary>
	[Native]
	public enum NSManagedObjectContextConcurrencyType : ulong {
		/// <summary>The context can only be used from the thread that created it. This type is deprecated.</summary>
		Confinement,
		/// <summary>The context creates and manages a private queue.</summary>
		PrivateQueue,
		/// <summary>The context is associated with the main queue.</summary>
		MainQueue,
	}

	// NUInteger -> NSManagedObjectContext.h
	/// <summary>Enumerates policies for merging.</summary>
	[Native]
	public enum NSMergePolicyType : ulong {
		/// <summary>Saving fails if there are merge conflicts.</summary>
		Error,
		/// <summary>Merges conflicts property by property, and changes in the persistent store win over in-memory changes.</summary>
		PropertyStoreTrump,
		/// <summary>Merges conflicts property by property, and in-memory changes win over changes in the persistent store.</summary>
		PropertyObjectTrump,
		/// <summary>For each conflicting object, the whole in-memory state replaces the state in the persistent store.</summary>
		Overwrite,
		/// <summary>In-memory changes to conflicting objects are discarded, and the persistent store version is kept.</summary>
		RollbackMerge,
	}

	// NUInteger -> NSFetchedResultsController.h
	/// <summary>Enumerates the kinds of changes that an <c>NSFetchedResultsController</c> reports.</summary>
	[Native]
	public enum NSFetchedResultsChangeType : ulong {
		/// <summary>An object was inserted.</summary>
		Insert = 1,
		/// <summary>An object was deleted.</summary>
		Delete = 2,
		/// <summary>An object was moved.</summary>
		Move = 3,
		/// <summary>An object was updated.</summary>
		Update = 4,
	}

	/// <summary>Enumerates the kind of results that can be returned from a batched update request.</summary>
	[Native]
	public enum NSBatchUpdateRequestResultType : ulong {
		/// <summary>The result is a Boolean that indicates whether the request succeeded.</summary>
		StatusOnly = 0,
		/// <summary>The result contains the object IDs of the updated rows.</summary>
		UpdatedObjectIDs = 1,
		/// <summary>The result is the number of updated rows.</summary>
		UpdatedObjectsCount = 2,
	}

	/// <summary>Enumerates the form of the result of a <see cref="CoreData.NSBatchDeleteRequest" />.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum NSBatchDeleteRequestResultType : ulong {
		/// <summary>The result is a Boolean that indicates whether the request succeeded.</summary>
		StatusOnly = 0,
		/// <summary>The result contains the object IDs of the deleted rows.</summary>
		ObjectIDs = 1,
		/// <summary>The result is the number of deleted rows.</summary>
		Count = 2,
	}

	/// <summary>Enumerates errors that can be encountered during validation.</summary>
	[Native]
	public enum ValidationErrorType : ulong {
		/// <summary>Indicates an error with a managed object.</summary>
		ManagedObjectValidation = 1550,
		/// <summary>Indicates that multiple errors occurred.</summary>
		MultipleErrors = 1560,
		/// <summary>Indicates that a mandatory property was missing.</summary>
		MissingMandatoryProperty = 1570,
		/// <summary>Indicates that a to-many relationship was bound to too few objects.</summary>
		RelationshipLacksMinimumCount = 1580,
		/// <summary>Indicates that a to-many relationship was bound to too many objects.</summary>
		RelationshipExceedsMaximumCount = 1590,
		/// <summary>Indicates that an attempt was made to delete a relationship that has a delete rule that denies deletion.</summary>
		RelationshipDeniedDelete = 1600,
		/// <summary>Indicates that a number was too large.</summary>
		NumberTooLarge = 1610,
		/// <summary>Indicates that a number was too small.</summary>
		NumberTooSmall = 1620,
		/// <summary>Indicates that a date was too late.</summary>
		DateTooLate = 1630,
		/// <summary>Indicates that a date was too soon.</summary>
		DateTooSoon = 1640,
		/// <summary>Indicates that a date was invalid.</summary>
		InvalidDate = 1650,
		/// <summary>Indicates that a string was too long.</summary>
		StringTooLong = 1660,
		/// <summary>Indicates that a string was too short.</summary>
		StringTooShort = 1670,
		/// <summary>Indicates that a pattern failed to match a string.</summary>
		StringPatternMatching = 1680,
		/// <summary>Indicates that a URI value can't be represented as a string.</summary>
		[MacCatalyst (13, 1)]
		InvalidUri = 1690,
	}

	/// <summary>Enumerates error codes that can be encountered while working with object graphs.</summary>
	[Native]
	public enum ObjectGraphManagementErrorType : ulong {
		/// <summary>Indicates that a lock could not be obtained on a managed object context.</summary>
		ManagedObjectContextLocking = 132000,
		/// <summary>Indicates that a lock could not be obtained on a persistent store.</summary>
		PersistentStoreCoordinatorLocking = 132010,
		/// <summary>Indicates that an attempt was made to fire a fault at an object that does not exist.</summary>
		ManagedObjectReferentialIntegrity = 133000,
		/// <summary>Indicates that an object being saved contains a relationship to an object in another store.</summary>
		ManagedObjectExternalRelationship = 133010,
		/// <summary>Indicates that a merge failed due to a merge policy.</summary>
		ManagedObjectMerge = 133020,
	}

	/// <summary>Enumerates error codes that can be encountered while working with persistent stores.</summary>
	[Native]
	public enum PersistentStoreErrorType : ulong {
		/// <summary>Indicates that an invalid type was encountered.</summary>
		InvalidType = 134000,
		/// <summary>Indicates that a store was encountered that did not match the specified type.</summary>
		TypeMismatch = 134010,
		/// <summary>Indicates that an incompatible schema was encountered, for example, one that specifies a table that is not present.</summary>
		IncompatibleSchema = 134020,
		/// <summary>Indicates that an error, such as a permissions error, was encountered while saving a persistent store.</summary>
		Save = 134030,
		/// <summary>Indicates that an error occurred while saving one or more stores in a container.</summary>
		IncompleteSave = 134040,
		/// <summary>Indicates that an unresolved merge conflict was encountered while saving.</summary>
		SaveConflicts = 134050,
		/// <summary>Indicates that an error occurred while performing an operation on persistent store.</summary>
		Operation = 134070,
		/// <summary>Indicates that an error occurred while trying to open a persistent store.</summary>
		Open = 134080,
		/// <summary>Indicates that connecting to a persistent store took too long.</summary>
		Timeout = 134090,
		/// <summary>Indicates that the entity version hashes in the persistent store are not compatible with the managed object model.</summary>
		IncompatibleVersionHash = 134100,
	}

	/// <summary>Enumerates error codes that can be encountered while migrating stores.</summary>
	[Native]
	public enum MigrationErrorType {
		/// <summary>An unspecified error occurred.</summary>
		Migration = 134110,
		/// <summary>The migration was canceled.</summary>
		MigrationCancelled = 134120,
		/// <summary>The source data model was missing.</summary>
		MigrationMissingSourceModel = 134130,
		/// <summary>The mapping model was missing.</summary>
		MigrationMissingMappingModel = 134140,
		/// <summary>There was a problem with the source store.</summary>
		MigrationManagerSourceStore = 134150,
		/// <summary>There was a problem with the destination store.</summary>
		MigrationManagerDestinationStore = 134160,
		/// <summary>An error occurred while processing an entity migration policy.</summary>
		EntityMigrationPolicy = 134170,
		/// <summary>An error occurred while creating an inferred mapping model.</summary>
		InferredMappingModel = 134190,
		/// <summary>An error occurred while importing an external record.</summary>
		ExternalRecordImport = 134200,
		/// <summary>The history token passed to a persistent history request is invalid.</summary>
		[MacCatalyst (13, 1)]
		HistoryTokenExpired = 134301,
	}

	/// <summary>Enumerates index types.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum NSFetchIndexElementType : ulong {
		/// <summary>Indicates indices into a binary tree.</summary>
		Binary,
		/// <summary>Indicates indices into an R-tree.</summary>
		RTree,
	}

	/// <summary>Enumerates the kinds of changes that a <see cref="CoreData.NSPersistentHistoryChange" /> can represent.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum NSPersistentHistoryChangeType : long {
		/// <summary>An object was inserted.</summary>
		Insert,
		/// <summary>An object was updated.</summary>
		Update,
		/// <summary>An object was deleted.</summary>
		Delete,
	}

	/// <summary>Enumerates the kinds of results that a <see cref="CoreData.NSPersistentHistoryChangeRequest" /> returns.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum NSPersistentHistoryResultType : long {
		/// <summary>The result is a Boolean that indicates whether the request succeeded.</summary>
		StatusOnly = 0,
		/// <summary>The result contains the object IDs of the changed objects.</summary>
		ObjectIds = 1,
		/// <summary>The result is a count. The Core Data headers describe it as the number of transactions, while Apple's documentation describes it as the number of persistent history changes.</summary>
		Count = 2,
		/// <summary>The result contains the persistent history transactions.</summary>
		TransactionsOnly = 3,
		/// <summary>The result contains the persistent history changes.</summary>
		ChangesOnly = 4,
		/// <summary>The result contains the persistent history transactions, together with their changes.</summary>
		TransactionsAndChanges = 5,
	}

	/// <summary>Enumerates the kinds of result that a batch insert request returns.</summary>
	[MacCatalyst (13, 1)]
	[Native]
	public enum NSBatchInsertRequestResultType : ulong {
		/// <summary>The result is a Boolean that indicates whether the request succeeded.</summary>
		StatusOnly = 0,
		/// <summary>The result is the object IDs of the rows that were inserted or updated.</summary>
		ObjectIds = 1,
		/// <summary>The result is the number of rows that were inserted or updated.</summary>
		Count = 2,
	}

	/// <summary>Enumerates the options for initializing the CloudKit schema of a persistent container.</summary>
	[MacCatalyst (13, 1)]
	[Flags]
	[Native]
	public enum NSPersistentCloudKitContainerSchemaInitializationOptions : ulong {
		/// <summary>Use the default behavior.</summary>
		None = 0x0,
		/// <summary>Validate the model and generate the records, but do not upload them to CloudKit. This is useful in unit tests to check that the model works with CloudKit.</summary>
		DryRun = 1 << 1,
		/// <summary>Log the generated records to the console.</summary>
		PrintSchema = 1 << 2,
	}

	/// <summary>Enumerates the kinds of result that a CloudKit container event request returns.</summary>
	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum NSPersistentCloudKitContainerEventResultType : long {
		/// <summary>The result is an array of <see cref="NSPersistentCloudKitContainerEvent" /> objects.</summary>
		Events = 0,
		/// <summary>The result is an array of counts of the matching events.</summary>
		CountEvents,
	}

	/// <summary>Enumerates the kinds of event that a persistent CloudKit container reports.</summary>
	[TV (14, 0), iOS (14, 0)]
	[MacCatalyst (14, 0)]
	[Native]
	public enum NSPersistentCloudKitContainerEventType : long {
		/// <summary>The container is setting up.</summary>
		Setup,
		/// <summary>The container is importing data from CloudKit.</summary>
		Import,
		/// <summary>The container is exporting data to CloudKit.</summary>
		Export,
	}

}
