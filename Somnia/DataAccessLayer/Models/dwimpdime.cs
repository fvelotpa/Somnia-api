using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// DWHE : importazione dati esterni , impost. per  scenario e per ditta e dimensione/fact
/// </summary>
[PrimaryKey("scd_codscen", "codditt", "scd_progr", "scd_coddimd", "scd_riga")]
[Table("dwimpdime")]
public partial class dwimpdime
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod scenario (in fase di estrazione)
    /// </summary>
    [Key]
    public short scd_codscen { get; set; }

    /// <summary>
    /// progressivo (id numerico del folgio di excel, o della tabella aggiuntiva da leggere, associato alla ditta/scenario)
    /// </summary>
    [Key]
    public int scd_progr { get; set; }

    /// <summary>
    /// n. progr. di campo aggiunto (o esistente) in tabdime (nei range ris. ai partner , dal 20.001 al 100.000) oppure  standard customizzato
    /// </summary>
    [Key]
    public int scd_coddimd { get; set; }

    /// <summary>
    /// n riga (per avere più volte lo stesso campo , nelle colonne multiple, else zero sempre)(hanno n riga uguale le colonne multiple dello stesso set di colonne)
    /// </summary>
    [Key]
    public int scd_riga { get; set; }

    /// <summary>
    /// numero progressivo di ordinamento delle righe (solo per poter dare un ordine di eleborazione, es anno, mese, gg, datmov)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal scd_order { get; set; }

    /// <summary>
    /// tipo cella:  K=costante F=cella unica fissa C=colonna  M = Colonna multipla E=calcolato dai suoi componenti, per le date
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string scd_tipocell { get; set; } = null!;

    /// <summary>
    /// Valore costante
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? scd_valcostan { get; set; }

    /// <summary>
    /// id della cella (per caso F=unica fissa) (solo per excel)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? scd_idcella { get; set; }

    /// <summary>
    /// id colonna (es A ) o nome campo tabella se Access o Sql server
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? scd_icol { get; set; }

    /// <summary>
    /// n. progr. di campo  associato 1 , colonne multiple (es. mese)
    /// </summary>
    public int scd_coddimdas1 { get; set; }

    /// <summary>
    /// Valore costante relativo alla colonna sopra (es. 1)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? scd_valcostanas1 { get; set; }

    /// <summary>
    /// id della cella che coniene il vaore del campo associato 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? scd_idcellaas1 { get; set; }

    /// <summary>
    /// n. progr. di campo associato 2 , colonne multiple (es. anno)
    /// </summary>
    public int scd_coddimdas2 { get; set; }

    /// <summary>
    /// Valore costante (es, 2009)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? scd_valcostanas2 { get; set; }

    /// <summary>
    /// id della cella che coniene il vaore del campo associato 2
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? scd_idcellaas2 { get; set; }

    /// <summary>
    /// n. progr. di campo associato 1 , colonne multiple (es.giorno)
    /// </summary>
    public int scd_coddimdas3 { get; set; }

    /// <summary>
    /// Valore costante (es, 31)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? scd_valcostanas3 { get; set; }

    /// <summary>
    /// id della cella che coniene il vaore del campo associato 3
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? scd_idcellaas3 { get; set; }
}
