package com.rationportal.repository;

import com.rationportal.enums.GrainType;
import com.rationportal.model.RationShopStock;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.List;
import java.util.Optional;

public interface RationShopStockRepository extends JpaRepository<RationShopStock, Long> {
    Optional<RationShopStock> findByShop_IdAndGrainType(Long shopId, GrainType grainType);

    List<RationShopStock> findByShop_Id(Long shopId);
}
