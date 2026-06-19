using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Telematico ottenuto da leaborazione di studi di settore
/// </summary>
[PrimaryKey("codditt", "std_anno", "std_codista", "std_progr", "std_tipred")]
[Table("studitel")]
public partial class studitel
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short std_anno { get; set; }

    /// <summary>
    /// Cod.ISTAT/atecofin attività
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string std_codista { get; set; } = null!;

    /// <summary>
    /// identificativo progressivo studio (punto/attività)
    /// </summary>
    [Key]
    public short std_progr { get; set; }

    /// <summary>
    /// modello dichiarazione: 1: unico PF- quadro RE, 2 = PF q. RF, 3 = PF q. RG, 4 = unico SP q. RE, 5=SP q. RF, 6=SP q. RG, 7=soc di capitali, 8=enti non comm q. RE, 9 = enti non comm q. RF, 10= enti non comm q. RG
    /// </summary>
    [Key]
    public int std_tipred { get; set; }

    /// <summary>
    /// file telematico
    /// </summary>
    [Unicode(false)]
    public string? std_telematico { get; set; }

    /// <summary>
    /// temporaneo per memorizzare codici non presenti nel database a richiesti al primo lancio degli studi
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string std_note { get; set; } = null!;
}
