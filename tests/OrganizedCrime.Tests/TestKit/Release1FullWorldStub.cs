using OrganizedCrime.Model;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

// Shared strict world stub; overrides and exceptions are characterized in OC-157.
internal abstract class Release1FullWorldStub : IRelease1SmallCourtesyWorld
{
    private FakeGameTimeWorld GameTime { get; } = new();
    private FakeProductCatalogWorld ProductCatalog { get; } = new();
    private FakeDeadDropWorld DeadDrop { get; } = new();
    private FakeHoldRoomWorld HoldRoom { get; } = new();
    private FakeWalletWorld Wallet { get; } = new();
    private FakeLockdownWorld Lockdown { get; } = new();
    private FakeDeadDropCashSlotWorld DeadDropCashSlot { get; } = new();
    private FakeFieldContactWorld FieldContact { get; } = new();

        public abstract Release1SmallCourtesyWorldReadStatus TryReadProductionActivity(out Release1ProductionActivitySnapshot activity);

        public Release1SmallCourtesyWorldReadStatus TryReadContext(out Release1StoryHostContextSnapshot context) => GameTime.TryReadContext(out context);
        public virtual Release1SmallCourtesyWorldReadStatus TryReadCanonicalTotalMinutes(out double totalMinutes) => GameTime.TryReadCanonicalTotalMinutes(out totalMinutes);
        public Release1SmallCourtesyWorldReadStatus TryReadProducts(out IReadOnlyList<Release1SmallCourtesyProductCandidate> products) => ProductCatalog.TryReadProducts(out products);
        public Release1SmallCourtesyWorldReadStatus TryReadDeadDrops(out IReadOnlyList<Release1SmallCourtesyDropCandidate> drops) => ProductCatalog.TryReadDeadDrops(out drops);
        public Release1SmallCourtesyWorldReadStatus TryReadPackaging(Release1SmallCourtesyPackageKind kind, out Release1SmallCourtesyPackagingCandidate packaging) => ProductCatalog.TryReadPackaging(kind, out packaging);
        public Release1SmallCourtesyWorldReadStatus TryReadDeadDropSlots(string deadDropGuid, out IReadOnlyList<Release1SmallCourtesySlotSnapshot> slots) => DeadDrop.TryReadDeadDropSlots(deadDropGuid, out slots);
        public Release1SmallCourtesyWorldReadStatus TryReadHoldRoom(out Release1HoldRoomSnapshot room) => HoldRoom.TryReadHoldRoom(out room);
        public Release1SmallCourtesyWorldMutationStatus TrySetSlotLocked(string deadDropGuid, int slotIndex, bool locked) => DeadDrop.TrySetSlotLocked(deadDropGuid, slotIndex, locked);
        public Release1SmallCourtesyWorldMutationStatus TryChangeSlotQuantity(string deadDropGuid, int slotIndex, int amount) => DeadDrop.TryChangeSlotQuantity(deadDropGuid, slotIndex, amount);
        public Release1SmallCourtesyWorldMutationStatus TryInsertPackagedProduct(string deadDropGuid, int slotIndex, string productId, string packagingId, int quantity, out string reason) => DeadDrop.TryInsertPackagedProduct(deadDropGuid, slotIndex, productId, packagingId, quantity, out reason);
        public Release1SmallCourtesyWorldReadStatus TrySubscribeDeadDropClosed(string deadDropGuid, Action<string> callback, out IRelease1SmallCourtesyDropSubscription? subscription) => DeadDrop.TrySubscribeDeadDropClosed(deadDropGuid, callback, out subscription);
        public virtual Release1SmallCourtesyWorldReadStatus TryReadCashBalance(out float balance) => Wallet.TryReadCashBalance(out balance);
        public virtual Release1SmallCourtesyWorldMutationStatus TryChangeCashBalance(float amount) => Wallet.TryChangeCashBalance(amount);
        public virtual Release1SmallCourtesyWorldMutationStatus TryDebitCashBalance(float amount) => Wallet.TryDebitCashBalance(amount);
        public virtual Release1SmallCourtesyWorldMutationStatus TryEngageLockdown(out string reason) => Lockdown.TryEngageLockdown(out reason);
        public virtual Release1SmallCourtesyWorldMutationStatus TryReleaseLockdown(out string reason) => Lockdown.TryReleaseLockdown(out reason);
        public Release1SmallCourtesyWorldReadStatus TryReadDeadDropSlotCashBalance(string deadDropGuid, int slotIndex, out float balance) => DeadDropCashSlot.TryReadDeadDropSlotCashBalance(deadDropGuid, slotIndex, out balance);
        public Release1SmallCourtesyWorldMutationStatus TryChangeDeadDropSlotCashBalance(string deadDropGuid, int slotIndex, float amount) => DeadDropCashSlot.TryChangeDeadDropSlotCashBalance(deadDropGuid, slotIndex, amount);
        public Release1SmallCourtesyWorldReadStatus TryReadHoldRoomSlotCashBalance(string closetGuid, int slotIndex, out float balance) => HoldRoom.TryReadHoldRoomSlotCashBalance(closetGuid, slotIndex, out balance);
        public Release1SmallCourtesyWorldMutationStatus TrySetHoldRoomSlotLocked(string closetGuid, int slotIndex, bool locked) => HoldRoom.TrySetHoldRoomSlotLocked(closetGuid, slotIndex, locked);
        public Release1SmallCourtesyWorldMutationStatus TryChangeHoldRoomSlotCashBalance(string closetGuid, int slotIndex, float amount) => HoldRoom.TryChangeHoldRoomSlotCashBalance(closetGuid, slotIndex, amount);
        public Release1SmallCourtesyWorldReadStatus TryReadFieldContact(string contactId, out Release1FieldContactSnapshot snapshot) => FieldContact.TryReadFieldContact(contactId, out snapshot);
        public Release1SmallCourtesyWorldMutationStatus TryDespawnFieldContact(string contactId, out string reason) => FieldContact.TryDespawnFieldContact(contactId, out reason);
        public Release1SmallCourtesyWorldMutationStatus TryProvokeFieldContact(string contactId, out string reason) => FieldContact.TryProvokeFieldContact(contactId, out reason);
        public Release1SmallCourtesyWorldMutationStatus TryParkFieldContact(string contactId, out string reason) => FieldContact.TryParkFieldContact(contactId, out reason);
        public Release1SmallCourtesyWorldMutationStatus TryUnparkFieldContact(string contactId, float aheadMetres, out string reason) => FieldContact.TryUnparkFieldContact(contactId, aheadMetres, out reason);
}
