using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "as_codcent", "codditt")]
[Table("TTASOPCE")]
public partial class TTASOPCE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod. centro
    /// </summary>
    [Key]
    public short as_codcent { get; set; }

    /// <summary>
    /// des centro
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? as_descent { get; set; }

    /// <summary>
    /// n turni
    /// </summary>
    public short as_nturni { get; set; }

    /// <summary>
    /// priorità as.. operai
    /// </summary>
    public short as_priorassop { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g01 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g02 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g03 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g04 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g05 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g06 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g07 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g08 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g09 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g10 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g11 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g12 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g13 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g14 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g15 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g16 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g17 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g18 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g19 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g20 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g21 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g22 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g23 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g24 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g25 { get; set; }

    /// <summary>
    /// operai assegnati  nel giorno
    /// </summary>
    public short as_g26 { get; set; }
}
