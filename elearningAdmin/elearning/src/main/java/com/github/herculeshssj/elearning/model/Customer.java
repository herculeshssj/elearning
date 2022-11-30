package com.github.herculeshssj.elearning.model;

import javax.persistence.Column;
import javax.persistence.Entity;
import javax.persistence.Id;

import org.openxava.annotations.Collapsed;
import org.openxava.annotations.Required;

import lombok.Getter;
import lombok.Setter;

@Entity
@Getter 
@Setter
public class Customer {
    
    @Id
    @Column(length = 6)
    int number;

    @Column(length = 50)
    @Required
    String name;
}
