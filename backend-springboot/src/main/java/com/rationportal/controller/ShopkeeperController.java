package com.rationportal.controller;

import com.rationportal.dto.AddCitizenRequest;
import com.rationportal.dto.DistributeRationRequest;
import com.rationportal.enums.AllocationStatus;
import com.rationportal.enums.RationCardStatus;
import com.rationportal.enums.UserRole;
import com.rationportal.enums.UserStatus;
import com.rationportal.model.*;
import com.rationportal.repository.*;
import com.rationportal.service.AuthTokenService;
import jakarta.validation.Valid;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.server.ResponseStatusException;
import org.springframework.transaction.annotation.Transactional;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@RestController
@RequestMapping("/api/Shopkeeper")
public class ShopkeeperController {
    private final AuthTokenService authTokenService;
    private final RationShopRepository rationShopRepository;
    private final RationCardRepository rationCardRepository;
    private final UserRepository userRepository;
    private final StockAllocationRepository stockAllocationRepository;
    private final RationShopStockRepository rationShopStockRepository;
    private final RationDistributionLogRepository distributionLogRepository;

    public ShopkeeperController(
        AuthTokenService authTokenService,
        RationShopRepository rationShopRepository,
        RationCardRepository rationCardRepository,
        UserRepository userRepository,
        StockAllocationRepository stockAllocationRepository,
        RationShopStockRepository rationShopStockRepository,
        RationDistributionLogRepository distributionLogRepository
    ) {
        this.authTokenService = authTokenService;
        this.rationShopRepository = rationShopRepository;
        this.rationCardRepository = rationCardRepository;
        this.userRepository = userRepository;
        this.stockAllocationRepository = stockAllocationRepository;
        this.rationShopStockRepository = rationShopStockRepository;
        this.distributionLogRepository = distributionLogRepository;
    }

    @GetMapping("/my-shop")
    public Map<String, Object> getMyShop(@RequestHeader(value = "Authorization", required = false) String authHeader) {
        User shopkeeper = requireShopkeeper(authHeader);
        RationShop shop = rationShopRepository.findByShopkeeper_Id(shopkeeper.getId())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "No shop assigned yet. Contact admin."));
        return toShopResponse(shop);
    }

    @GetMapping("/my-citizens")
    public List<Map<String, Object>> getCitizensUnderShop(
        @RequestHeader(value = "Authorization", required = false) String authHeader
    ) {
        User shopkeeper = requireShopkeeper(authHeader);
        RationShop shop = rationShopRepository.findByShopkeeper_Id(shopkeeper.getId())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Shop not found"));
        return rationCardRepository.findByShop_Id(shop.getId())
            .stream()
            .map(this::toCitizenResponse)
            .collect(Collectors.toList());
    }

    @PostMapping("/add-citizen")
    public Map<String, Object> addCitizen(
        @RequestHeader(value = "Authorization", required = false) String authHeader,
        @Valid @RequestBody AddCitizenRequest request
    ) {
        User shopkeeper = requireShopkeeper(authHeader);
        RationShop shop = rationShopRepository.findByShopkeeper_Id(shopkeeper.getId())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "You don't have a shop. Contact admin."));

        User citizen = userRepository.findByEmail(request.getCitizenEmail())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Citizen not found"));

        if (citizen.getRole() != UserRole.CITIZEN) {
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST, "User is not a citizen");
        }

        if (rationCardRepository.findByCitizenEmail(request.getCitizenEmail()).isPresent()) {
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST, "This citizen already has a ration card");
        }

        if (rationCardRepository.existsByCardNumber(request.getCardNumber())) {
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST, "This card number already exists");
        }

        RationCard rationCard = new RationCard();
        rationCard.setCardNumber(request.getCardNumber());
        rationCard.setCitizenEmail(request.getCitizenEmail());
        rationCard.setHeadOfFamilyName(request.getHeadOfFamilyName());
        rationCard.setFamilyMemberCount(request.getFamilyMemberCount());
        rationCard.setAddress(request.getAddress());
        rationCard.setShop(shop);
        rationCard.setStatus(RationCardStatus.ACTIVE);
        rationCard.setIssueDate(LocalDateTime.now());
        rationCardRepository.save(rationCard);

        if (citizen.getStatus() != UserStatus.ACTIVE) {
            citizen.setStatus(UserStatus.ACTIVE);
            userRepository.save(citizen);
        }

        Map<String, Object> response = new HashMap<>();
        response.put("message", "Citizen verified and added successfully");
        response.put("rationCard", toCitizenResponse(rationCard));
        return response;
    }

    @GetMapping("/my-allocations")
    public List<Map<String, Object>> getMyAllocations(
        @RequestHeader(value = "Authorization", required = false) String authHeader
    ) {
        User shopkeeper = requireShopkeeper(authHeader);
        RationShop shop = rationShopRepository.findByShopkeeper_Id(shopkeeper.getId())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Shop not found"));
        return stockAllocationRepository.findByShop_IdOrderByAllocationDateDesc(shop.getId())
            .stream()
            .map(this::toAllocationResponse)
            .collect(Collectors.toList());
    }

    @PostMapping("/confirm-stock")
    @Transactional
    public Map<String, Object> confirmAllPendingStock(
        @RequestHeader(value = "Authorization", required = false) String authHeader
    ) {
        User shopkeeper = requireShopkeeper(authHeader);
        RationShop shop = rationShopRepository.findByShopkeeper_Id(shopkeeper.getId())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Shop not found"));

        List<StockAllocation> pendingAllocations = stockAllocationRepository
            .findByShop_IdAndStatus(shop.getId(), AllocationStatus.PENDING);

        if (pendingAllocations.isEmpty()) {
            return Map.of("message", "No pending allocations to confirm");
        }

        for (StockAllocation allocation : pendingAllocations) {
            RationShopStock stock = rationShopStockRepository
                .findByShop_IdAndGrainType(shop.getId(), allocation.getGrainType())
                .orElseGet(() -> {
                    RationShopStock newStock = new RationShopStock();
                    newStock.setShop(shop);
                    newStock.setGrainType(allocation.getGrainType());
                    newStock.setQuantity(BigDecimal.ZERO);
                    return newStock;
                });

            stock.setQuantity(stock.getQuantity().add(allocation.getQuantity()));
            stock.setLastUpdated(LocalDateTime.now());
            rationShopStockRepository.save(stock);

            allocation.setStatus(AllocationStatus.CONFIRMED);
            stockAllocationRepository.save(allocation);
        }

        return Map.of("message", "Stock received and updated successfully");
    }

    @GetMapping("/current-stock")
    public List<Map<String, Object>> viewCurrentStock(
        @RequestHeader(value = "Authorization", required = false) String authHeader
    ) {
        User shopkeeper = requireShopkeeper(authHeader);
        RationShop shop = rationShopRepository.findByShopkeeper_Id(shopkeeper.getId())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Shop not found"));

        return rationShopStockRepository.findByShop_Id(shop.getId())
            .stream()
            .map(this::toStockResponse)
            .collect(Collectors.toList());
    }

    @PostMapping("/distribute-ration")
    @Transactional
    public Map<String, Object> distributeRation(
        @RequestHeader(value = "Authorization", required = false) String authHeader,
        @Valid @RequestBody DistributeRationRequest request
    ) {
        User shopkeeper = requireShopkeeper(authHeader);
        RationShop shop = rationShopRepository.findByShopkeeper_Id(shopkeeper.getId())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Shop not found"));

        RationCard rationCard = rationCardRepository.findById(request.getCardNumber())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Ration card not found"));

        if (!rationCard.getShop().getId().equals(shop.getId())) {
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST, "Citizen not found under your shop");
        }

        if (rationCard.getStatus() != RationCardStatus.ACTIVE) {
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST, "Ration card not active");
        }

        RationShopStock stock = rationShopStockRepository
            .findByShop_IdAndGrainType(shop.getId(), request.getGrainType())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.BAD_REQUEST, "No stock available for this grain"));

        if (stock.getQuantity().compareTo(request.getQuantity()) < 0) {
            throw new ResponseStatusException(HttpStatus.BAD_REQUEST, "Insufficient stock");
        }

        stock.setQuantity(stock.getQuantity().subtract(request.getQuantity()));
        stock.setLastUpdated(LocalDateTime.now());
        rationShopStockRepository.save(stock);

        RationDistributionLog log = new RationDistributionLog();
        log.setRationCard(rationCard);
        log.setShop(shop);
        log.setGrainType(request.getGrainType());
        log.setQuantity(request.getQuantity());
        log.setDistributionDate(LocalDateTime.now());
        distributionLogRepository.save(log);

        return Map.of("message", "Ration distributed successfully");
    }

    @GetMapping("/distribution-history")
    public List<Map<String, Object>> getDistributionHistory(
        @RequestHeader(value = "Authorization", required = false) String authHeader
    ) {
        User shopkeeper = requireShopkeeper(authHeader);
        RationShop shop = rationShopRepository.findByShopkeeper_Id(shopkeeper.getId())
            .orElseThrow(() -> new ResponseStatusException(HttpStatus.NOT_FOUND, "Shop not found"));

        return distributionLogRepository.findByShop_IdOrderByDistributionDateDesc(shop.getId())
            .stream()
            .map(this::toDistributionLogResponse)
            .collect(Collectors.toList());
    }

    private User requireShopkeeper(String authHeader) {
        User user = authTokenService.requireUser(authHeader);
        if (user.getRole() != UserRole.SHOPKEEPER) {
            throw new ResponseStatusException(HttpStatus.FORBIDDEN, "Access denied");
        }
        return user;
    }

    private Map<String, Object> toShopResponse(RationShop shop) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("shopId", shop.getId());
        payload.put("shopName", shop.getShopName());
        payload.put("location", shop.getLocation());
        payload.put("status", shop.getStatus().getLabel());
        return payload;
    }

    private Map<String, Object> toCitizenResponse(RationCard card) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("cardNumber", card.getCardNumber());
        payload.put("headOfFamilyName", card.getHeadOfFamilyName());
        payload.put("familyMemberCount", card.getFamilyMemberCount());
        payload.put("address", card.getAddress());
        payload.put("citizenEmail", card.getCitizenEmail());
        payload.put("status", card.getStatus().getLabel());
        payload.put("issueDate", card.getIssueDate());
        return payload;
    }

    private Map<String, Object> toAllocationResponse(StockAllocation allocation) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("allocationId", allocation.getId());
        payload.put("grainType", allocation.getGrainType().getLabel());
        payload.put("quantity", allocation.getQuantity());
        payload.put("allocationDate", allocation.getAllocationDate());
        payload.put("status", allocation.getStatus().getLabel());
        return payload;
    }

    private Map<String, Object> toStockResponse(RationShopStock stock) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("grainType", stock.getGrainType().getLabel());
        payload.put("quantity", stock.getQuantity());
        payload.put("lastUpdated", stock.getLastUpdated());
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
        return payload;
    }
}
