package com.rationportal.repository;

import com.rationportal.model.RationShop;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.Optional;

public interface RationShopRepository extends JpaRepository<RationShop, Long> {
    Optional<RationShop> findByShopkeeper_Id(Long shopkeeperId);
}
