using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

public partial class apper
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Mesi storico documenti
    /// </summary>
    public short ap_mesistoricodoc { get; set; }

    /// <summary>
    /// Mesi storico ordini
    /// </summary>
    public short ap_mesistoricoord { get; set; }

    /// <summary>
    /// Mesi storico offerte
    /// </summary>
    public short ap_mesistoricooff { get; set; }
}
