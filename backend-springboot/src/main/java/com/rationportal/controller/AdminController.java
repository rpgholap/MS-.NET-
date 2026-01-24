package com.rationportal.controller;

import com.rationportal.dto.AllocateStockRequest;
import com.rationportal.dto.CreateShopRequest;
import com.rationportal.dto.EntitlementRequest;
import com.rationportal.enums.AllocationStatus;
import com.rationportal.enums.UserRole;
import com.rationportal.enums.UserStatus;
import com.rationportal.model.*;
import com.rationportal.repository.*;
import jakarta.validation.Valid;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.server.ResponseStatusException;

import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@RestController
@RequestMapping("/api/Admin")
public class AdminController {
    private final UserRepository userRepository;
    private final RationShopRepository rationShopRepository;
    private final StockAllocationRepository stockAllocationRepository;
    private final MonthlyEntitlementRepository monthlyEntitlementRepository;
    private final RationCardRepository rationCardRepository;
    private final RationDistributionLogRepository distributionLogRepository;

    public AdminController(
        UserRepository userRepository,
        RationShopRepository rationShopRepository,
        StockAllocationRepository stockAllocationRepository,
        MonthlyEntitlementRepository monthlyEntitlementRepository,
        RationCardRepository rationCardRepository,
        RationDistributionLogRepository distributionLogRepository
    ) {
        this.userRepository = userRepository;
        this.rationShopRepository = rationShopRepository;
        this.stockAllocationRepository = stockAllocationRepository;
        this.monthlyEntitlementRepository = monthlyEntitlementRepository;
        this.rationCardRepository = rationCardRepository;
        this.distributionLogRepository = distributionLogRepository;
    }

    @GetMapping("/pending-shopkeepers")
    public List<Map<String, Object>> getPendingShopkeepers() {
        return userRepository.findByRoleAndStatus(UserRole.SHOPKEEPER, UserStatus.INACTIVE)
            .stream()
            .map(this::toShopkeeperResponse)
            .collect(Collectors.toList());
    }

    @GetMapping("/shopkeepers")
    public List<Map<String, Object>> getAllShopkeepers() {
        return userRepository.findByRole(UserRole.SHOPKEEPER)
            .stream()
            .map(this::toShopkeeperResponse)
            .collect(Collectors.toList());
    }

    @PutMapping("/approve-shopkeeper/{shopkeeperId}")
    public Map<String, Object> approveShopkeeper(@PathVariable Long shopkeeperId) {
        User shopkeeper = getShopkeeperById(shopkeeperId);
        shopkeeper.setStatus(UserStatus.ACTIVE);
        userRepository.save(shopkeeper);
        return Map.of("message", "Shopkeeper approved successfully");
    }

    @PutMapping("/suspend-shopkeeper/{shopkeeperId}")
    public Map<String, Object> suspendShopkeeper(@PathVariable Long shopkeeperId) {
        User shopkeeper = getShopkeeperById(shopkeeperId);
        shopkeeper.setStatus(UserStatus.SUSPENDED);
        userRepository.save(shopkeeper);
        return Map.of("message", "Shopkeeper suspended successfully");
    }

    @PostMapping("/create-shop")
    public Map<String, Object> createShop(@Valid @RequestBody CreateShopRequest request) {
        User shopkeeper = getShopkeeperById(request.getShopkeeperId());
        if (shopkeeper.getStatus() != UserStatus.ACTIVE) {
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST, "Shopkeeper must be active to create shop");
        }

        if (rationShopRepository.findByShopkeeper_Id(shopkeeper.getId()).isPresent()) {
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST, "Shop already exists for this shopkeeper");
        }

        RationShop shop = new RationShop();
        shop.setShopName(request.getShopName());
        shop.setLocation(request.getLocation());
        shop.setShopkeeper(shopkeeper);
        rationShopRepository.save(shop);

        Map<String, Object> response = new HashMap<>();
        response.put("message", "Shop created successfully");
        response.put("shop", toShopResponse(shop));
        return response;
    }

    @GetMapping("/shops")
    public List<Map<String, Object>> getAllShops() {
        return rationShopRepository.findAll()
            .stream()
            .map(this::toShopResponse)
            .collect(Collectors.toList());
    }

    @GetMapping("/shops/{shopId}")
    public Map<String, Object> getShopById(@PathVariable Long shopId) {
        RationShop shop = rationShopRepository.findById(shopId)
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Shop not found"));
        return toShopResponse(shop);
    }

    @PostMapping("/allocate-stock")
    public Map<String, Object> allocateStock(@Valid @RequestBody AllocateStockRequest request) {
        RationShop shop = rationShopRepository.findById(request.getShopId())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Shop not found"));

        StockAllocation allocation = new StockAllocation();
        allocation.setShop(shop);
        allocation.setGrainType(request.getGrainType());
        allocation.setQuantity(request.getQuantity());
        allocation.setAllocationDate(request.getAllocationDate());
        allocation.setStatus(AllocationStatus.PENDING);

        stockAllocationRepository.save(allocation);

        Map<String, Object> response = new HashMap<>();
        response.put("message", "Stock allocated successfully");
        response.put("allocation", toAllocationResponse(allocation));
        return response;
    }

    @GetMapping("/allocations")
    public List<Map<String, Object>> getAllAllocations() {
        return stockAllocationRepository.findAll()
            .stream()
            .map(this::toAllocationResponse)
            .collect(Collectors.toList());
    }

    @GetMapping("/allocations/shop/{shopId}")
    public List<Map<String, Object>> getAllocationsByShop(@PathVariable Long shopId) {
        return stockAllocationRepository.findByShop_IdOrderByAllocationDateDesc(shopId)
            .stream()
            .map(this::toAllocationResponse)
            .collect(Collectors.toList());
    }

    @PostMapping("/create-entitlement")
    public Map<String, Object> createEntitlement(@Valid @RequestBody EntitlementRequest request) {
        if (monthlyEntitlementRepository
            .findByGrainTypeAndMonthAndYear(request.getGrainType(), request.getMonth(), request.getYear())
            .isPresent()) {
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST, "Entitlement already exists for this grain and month");
        }

        MonthlyEntitlement entitlement = new MonthlyEntitlement();
        entitlement.setGrainType(request.getGrainType());
        entitlement.setQuantityPerPerson(request.getQuantityPerPerson());
        entitlement.setMonth(request.getMonth());
        entitlement.setYear(request.getYear());
        monthlyEntitlementRepository.save(entitlement);

        return Map.of("message", "Entitlement created successfully");
    }

    @PutMapping("/update-entitlement/{entitlementId}")
    public Map<String, Object> updateEntitlement(
        @PathVariable Long entitlementId,
        @Valid @RequestBody EntitlementRequest request
    ) {
        MonthlyEntitlement entitlement = monthlyEntitlementRepository.findById(entitlementId)
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Entitlement not found"));

        entitlement.setGrainType(request.getGrainType());
        entitlement.setQuantityPerPerson(request.getQuantityPerPerson());
        entitlement.setMonth(request.getMonth());
        entitlement.setYear(request.getYear());
        monthlyEntitlementRepository.save(entitlement);

        return Map.of("message", "Entitlement updated successfully");
    }

    @GetMapping("/entitlements")
    public List<Map<String, Object>> getAllEntitlements() {
        return monthlyEntitlementRepository.findAll()
            .stream()
            .map(this::toEntitlementResponse)
            .collect(Collectors.toList());
    }

    @GetMapping("/families")
    public List<Map<String, Object>> getAllFamilies() {
        return rationCardRepository.findAll()
            .stream()
            .map(this::toFamilyResponse)
            .collect(Collectors.toList());
    }

    @GetMapping("/distribution-logs")
    public List<Map<String, Object>> getDistributionLogs() {
        return distributionLogRepository.findAllByOrderByDistributionDateDesc()
            .stream()
            .map(this::toDistributionLogResponse)
            .collect(Collectors.toList());
    }

    private User getShopkeeperById(Long shopkeeperId) {
        User user = userRepository.findById(shopkeeperId)
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Shopkeeper not found"));
        if (user.getRole() != UserRole.SHOPKEEPER) {
            throw new ResponseStatusException(HttpStatus.NOT_FOUND, "Shopkeeper not found");
        }
        return user;
    }

    private Map<String, Object> toShopkeeperResponse(User user) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("userId", user.getId());
        payload.put("name", user.getName());
        payload.put("email", user.getEmail());
        payload.put("status", user.getStatus().getLabel());
        payload.put("createdAt", user.getCreatedAt());
        return payload;
    }

    private Map<String, Object> toShopResponse(RationShop shop) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("shopId", shop.getId());
        payload.put("shopName", shop.getShopName());
        payload.put("location", shop.getLocation());
        payload.put("status", shop.getStatus().getLabel());
        payload.put("createdAt", shop.getCreatedAt());
        payload.put("shopkeeperId", shop.getShopkeeper().getId());

        Map<String, Object> shopkeeper = new HashMap<>();
        shopkeeper.put("userId", shop.getShopkeeper().getId());
        shopkeeper.put("name", shop.getShopkeeper().getName());
        shopkeeper.put("email", shop.getShopkeeper().getEmail());
        shopkeeper.put("status", shop.getShopkeeper().getStatus().getLabel());
        payload.put("shopkeeper", shopkeeper);
        return payload;
    }

    private Map<String, Object> toAllocationResponse(StockAllocation allocation) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("allocationId", allocation.getId());
        payload.put("grainType", allocation.getGrainType().getLabel());
        payload.put("quantity", allocation.getQuantity());
        payload.put("allocationDate", allocation.getAllocationDate());
        payload.put("status", allocation.getStatus().getLabel());
        payload.put("shop", toShopSummary(allocation.getShop()));
        return payload;
    }

    private Map<String, Object> toEntitlementResponse(MonthlyEntitlement entitlement) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("entitlementId", entitlement.getId());
        payload.put("grainType", entitlement.getGrainType().getLabel());
        payload.put("quantityPerPerson", entitlement.getQuantityPerPerson());
        payload.put("month", entitlement.getMonth());
        payload.put("year", entitlement.getYear());
        return payload;
    }

    private Map<String, Object> toFamilyResponse(RationCard card) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("cardNumber", card.getCardNumber());
        payload.put("headOfFamilyName", card.getHeadOfFamilyName());
        payload.put("familyMemberCount", card.getFamilyMemberCount());
        payload.put("address", card.getAddress());
        payload.put("status", card.getStatus().getLabel());
        payload.put("issueDate", card.getIssueDate());
        payload.put("shop", toShopSummary(card.getShop()));
        return payload;
    }

    private Map<String, Object> toDistributionLogResponse(RationDistributionLog log) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("distributionId", log.getId());
        payload.put("cardNumber", log.getRationCard().getCardNumber());
        payload.put("grainType", log.getGrainType().getLabel());
        payload.put("quantity", log.getQuantity());
        payload.put("distributionDate", log.getDistributionDate());
        payload.put("status", log.getStatus().getLabel());
        payload.put("shop", toShopSummary(log.getShop()));
        Map<String, Object> rationCard = new HashMap<>();
        rationCard.put("headOfFamilyName", log.getRationCard().getHeadOfFamilyName());
        payload.put("rationCard", rationCard);
        return payload;
    }

    private Map<String, Object> toShopSummary(RationShop shop) {
        Map<String, Object> summary = new HashMap<>();
        summary.put("shopId", shop.getId());
        summary.put("shopName", shop.getShopName());
        summary.put("location", shop.getLocation());
        return summary;
    }
}
