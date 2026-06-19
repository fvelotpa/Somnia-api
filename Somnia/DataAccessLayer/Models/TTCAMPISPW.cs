using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tdo_progr", "codditt")]
[Table("TTCAMPISPW")]
public partial class TTCAMPISPW
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Id. del documento
    /// </summary>
    [Key]
    public int tdo_progr { get; set; }

    /// <summary>
    /// N. Commessa
    /// </summary>
    public int tdo_commeca { get; set; }

    /// <summary>
    /// Num. progressivo task nella commessa
    /// </summary>
    public int tdo_taskid { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp1 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp1 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp2 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp2 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp3 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp3 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp4 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp4 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp5 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp5 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp6 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_valorecsp6 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_nomecsp7 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp7 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp8 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp8 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp9 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp9 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp10 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp10 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp11 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp11 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp12 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp12 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp13 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp13 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp14 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp14 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp15 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp15 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp16 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp16 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp17 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp17 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp18 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp18 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp19 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp19 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp20 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp20 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp21 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp21 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp22 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp22 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp23 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp23 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp24 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp24 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp25 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp25 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp26 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp26 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp27 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp27 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp28 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp28 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp29 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp29 { get; set; }

    /// <summary>
    /// nome campo speciale 1
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tdo_nomecsp30 { get; set; }

    /// <summary>
    /// valore campo speciale 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tdo_valorecsp30 { get; set; }
}
