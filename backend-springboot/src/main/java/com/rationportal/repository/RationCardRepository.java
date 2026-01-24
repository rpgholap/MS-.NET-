package com.rationportal.repository;

import com.rationportal.model.RationCard;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.List;
import java.util.Optional;

public interface RationCardRepository extends JpaRepository<RationCard, String> {
    Optional<RationCard> findByCitizenEmail(String citizenEmail);

    List<RationCard> findByShop_Id(Long shopId);

    boolean existsByCardNumber(String cardNumber);
}
