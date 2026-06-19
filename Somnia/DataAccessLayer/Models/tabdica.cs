using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dimesioni ulteriori CA
/// </summary>
[Table("tabdica")]
public partial class tabdica
{
    /// <summary>
    /// Cod. dimensione ca
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddica { get; set; } = null!;

    /// <summary>
    /// Descr.  dimensione ca
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desdica { get; set; }

    /// <summary>
    /// applica a:  E=centro C=commesse L=linea-prodotto D=divisione S=stab. filiale negozio A=articolo K=cliente
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_applicaa { get; set; } = null!;

    /// <summary>
    /// Lunghezza (tra 1 e 12) non modifcabile dopo se sono già presenti rk
    /// </summary>
    public short tb_lung { get; set; }

    /// <summary>
    /// livello gerarchia (1 = crossditta), da 1 a 4
    /// </summary>
    public int tb_liv { get; set; }

    /// <summary>
    /// Cod. dimensione ca padre (se liv &gt; 1 )
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string tb_coddicap { get; set; } = null!;

    /// <summary>
    /// tipologia di centro di costo/ecc per applic. schema (ad un  un tipologia solo uno schema, a parità di esercizio revisione)
    /// </summary>
    public short tb_codtcdc { get; set; }
}
