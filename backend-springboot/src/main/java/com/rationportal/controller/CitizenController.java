package com.rationportal.controller;

import com.rationportal.enums.UserRole;
import com.rationportal.model.RationCard;
import com.rationportal.model.RationDistributionLog;
import com.rationportal.model.RationShop;
import com.rationportal.model.User;
import com.rationportal.repository.MonthlyEntitlementRepository;
import com.rationportal.repository.RationCardRepository;
import com.rationportal.repository.RationDistributionLogRepository;
import com.rationportal.service.AuthTokenService;
import org.springframework.http.HttpStatus;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.server.ResponseStatusException;

import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@RestController
@RequestMapping("/api/Citizen")
public class CitizenController {
    private final AuthTokenService authTokenService;
    private final RationCardRepository rationCardRepository;
    private final RationDistributionLogRepository distributionLogRepository;
    private final MonthlyEntitlementRepository monthlyEntitlementRepository;

    public CitizenController(
        AuthTokenService authTokenService,
        RationCardRepository rationCardRepository,
        RationDistributionLogRepository distributionLogRepository,
        MonthlyEntitlementRepository monthlyEntitlementRepository
    ) {
        this.authTokenService = authTokenService;
        this.rationCardRepository = rationCardRepository;
        this.distributionLogRepository = distributionLogRepository;
        this.monthlyEntitlementRepository = monthlyEntitlementRepository;
    }

    @GetMapping("/my-ration-card")
    public Map<String, Object> getMyRationCard(
        @RequestHeader(value = "Authorization", required = false) String authHeader
    ) {
        User citizen = requireCitizen(authHeader);
        return rationCardRepository.findByCitizenEmail(citizen.getEmail())
            .map(this::toRationCardResponse)
            .orElse(null);
    }

    @GetMapping("/my-entitlements")
    public List<Map<String, Object>> getMyEntitlements(
        @RequestHeader(value = "Authorization", required = false) String authHeader
    ) {
        requireCitizen(authHeader);
        return monthlyEntitlementRepository.findAll()
            .stream()
            .map(entitlement -> {
                Map<String, Object> payload = new HashMap<>();
                payload.put("entitlementId", entitlement.getId());
                payload.put("grainType", entitlement.getGrainType().getLabel());
                payload.put("quantityPerPerson", entitlement.getQuantityPerPerson());
                payload.put("month", entitlement.getMonth());
                payload.put("year", entitlement.getYear());
                return payload;
            })
            .collect(Collectors.toList());
    }

    @GetMapping("/my-distributions")
    public List<Map<String, Object>> getMyDistributions(
        @RequestHeader(value = "Authorization", required = false) String authHeader
    ) {
        User citizen = requireCitizen(authHeader);
        return distributionLogRepository.findByRationCard_CitizenEmailOrderByDistributionDateDesc(citizen.getEmail())
            .stream()
            .map(this::toDistributionResponse)
            .collect(Collectors.toList());
    }

    private User requireCitizen(String authHeader) {
        User user = authTokenService.requireUser(authHeader);
        if (user.getRole() != UserRole.CITIZEN) {
            throw new ResponseStatusException(HttpStatus.FORBIDDEN, "Access denied");
        }
        return user;
    }

    private Map<String, Object> toRationCardResponse(RationCard card) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("cardNumber", card.getCardNumber());
        payload.put("headOfFamilyName", card.getHeadOfFamilyName());
        payload.put("familyMemberCount", card.getFamilyMemberCount());
        payload.put("address", card.getAddress());
        payload.put("status", card.getStatus().getLabel());
        payload.put("issueDate", card.getIssueDate());
        payload.put("shop", toShopSummary(card));
        return payload;
    }

    private Map<String, Object> toDistributionResponse(RationDistributionLog log) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("distributionId", log.getId());
        payload.put("grainType", log.getGrainType().getLabel());
        payload.put("quantity", log.getQuantity());
        payload.put("distributionDate", log.getDistributionDate());
        payload.put("status", log.getStatus().getLabel());
        payload.put("shop", toShopSummary(log.getShop()));
        return payload;
    }

    private Map<String, Object> toShopSummary(RationCard card) {
        return toShopSummary(card.getShop());
    }

    private Map<String, Object> toShopSummary(RationShop shop) {
        Map<String, Object> payload = new HashMap<>();
        payload.put("shopId", shop.getId());
        payload.put("shopName", shop.getShopName());
        payload.put("location", shop.getLocation());
        return payload;
    }
}
