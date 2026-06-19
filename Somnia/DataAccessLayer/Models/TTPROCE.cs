using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codcesp", "codditt")]
[Table("TTPROCES")]
public partial class TTPROCE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. cespite
    /// </summary>
    [Key]
    public int tt_codcesp { get; set; }

    /// <summary>
    /// valore cespite (fiscale) (saldo)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_valore { get; set; }

    /// <summary>
    /// fondo amm. normale (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_foamm { get; set; }

    /// <summary>
    /// fondo amm. anticipato (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_foamant { get; set; }

    /// <summary>
    /// fondo (toatle importo)  amm. deducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_ammded { get; set; }

    /// <summary>
    /// fondo (totale importo)  amm. indeducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_amnoded { get; set; }

    /// <summary>
    /// fondo (toale Importo) amm. perso (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_amnodedf { get; set; }

    /// <summary>
    /// plusvalenze (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_plusval { get; set; }

    /// <summary>
    /// minusvalenze (fiscale.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_minusval { get; set; }

    /// <summary>
    /// plusvalenze non tassabili (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_plusvaltas { get; set; }

    /// <summary>
    /// valore cespite (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civvalore { get; set; }

    /// <summary>
    /// fondo amm. normale (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civfoamm { get; set; }

    /// <summary>
    /// fondo amm. anticipato (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civfoamant { get; set; }

    /// <summary>
    /// plusvalenze (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civplusval { get; set; }

    /// <summary>
    /// minusvalenze (civil.) ... fin qui 8.0.......
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civminusval { get; set; }

    /// <summary>
    /// minusvalenze non deducibili (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_minusnoded { get; set; }

    /// <summary>
    /// Valore di cessione (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_valvend { get; set; }

    /// <summary>
    /// Valore di cessione (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civvalvend { get; set; }

    /// <summary>
    /// quantità (per acqisto, vendita, ecc.) ...
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant { get; set; }

    /// <summary>
    /// Status cespite (1=in uso 2=estinto 3=ceduto 4=disinvestito 5=non ancora in uso) aggiornato al movimento (per le stampe sit. a data)
    /// </summary>
    public short tt_status { get; set; }

    /// <summary>
    /// Status civilistico (1=in uso 2=estinto 3=ceduto 4=disinvestito 5=non ancora in uso) aggiornato al movimento (per le stampe sit. a data)
    /// </summary>
    public short tt_civstatus { get; set; }

    /// <summary>
    /// incremento di valore (per la stampa acquisti/ increm/ decrem) fiscale (di mov. dell&apos;anno elaborato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrvalore { get; set; }

    /// <summary>
    /// decrementi di valore (per la stampa acquisti/ increm/ decrem) fiscale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_decrvalore { get; set; }

    /// <summary>
    /// incrementi/decermnti dei fondi (fiscali)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecfoamm { get; set; }

    /// <summary>
    /// incrementi/decermnti dei fondi amm. anticp. (fiscali)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecfoamant { get; set; }

    /// <summary>
    /// incrementi/decermnti dei fondi  PERSI  (fiscali)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecfonnd { get; set; }

    /// <summary>
    /// incr/decr plusvalenze (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecplusval { get; set; }

    /// <summary>
    /// incrdecr minusvalenze (fiscale.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecminusval { get; set; }

    /// <summary>
    /// Incremento plusvalenze non tassabili (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecplusvaltas { get; set; }

    /// <summary>
    /// Incremento minusvalenze non deducibili (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecminusnd { get; set; }

    /// <summary>
    /// incr/decr valori di cessione (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecvalvend { get; set; }

    /// <summary>
    /// incremento di valore (per la stampa acquisti/ increm/ decrem) civilistico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civincrvalore { get; set; }

    /// <summary>
    /// decrementi di valore (per la stampa acquisti/ increm/ decrem) civilitico
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civdecrvalore { get; set; }

    /// <summary>
    /// incrementi/decermnti dei fondi (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civincrdecfoamm { get; set; }

    /// <summary>
    /// incrementi/decermnti dei fondi anticipati (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civincrdecfoamant { get; set; }

    /// <summary>
    /// Incremento plusvalenze (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civincrdecplusval { get; set; }

    /// <summary>
    /// Incremento minusvalenze (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civincrdecminusval { get; set; }

    /// <summary>
    /// incr/decr valori di cessione (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civincrdecvalvend { get; set; }

    /// <summary>
    /// Cod. cespite principale di rif. (per gli accessori e le riparazioni) (solo per la stampa dei cespiti/accessori) .. altri sotto:
    /// </summary>
    public int tt_codcepr { get; set; }

    /// <summary>
    /// Importo amm. anticipato indeducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_amannoded { get; set; }

    /// <summary>
    /// fondo amm. non deducibile accellerato (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_amacnoded { get; set; }

    /// <summary>
    /// fondo amm. accell. (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_foamac { get; set; }

    /// <summary>
    /// fondo amm.inf al minimo (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_foamim { get; set; }

    /// <summary>
    /// fondo amm. mannaia (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_foamma { get; set; }

    /// <summary>
    /// fondo amm. spesabile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_foamspe { get; set; }

    /// <summary>
    /// fondo amm. accell. (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civfoamac { get; set; }

    /// <summary>
    /// fondo amm.inf al minimo (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civfoamim { get; set; }

    /// <summary>
    /// fondo amm. mannaia (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civfoamma { get; set; }

    /// <summary>
    /// fondo amm. spesabile (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civfoamspe { get; set; }

    /// <summary>
    /// Increm/decr. Importo totale amm. o indeducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecamnoded { get; set; }

    /// <summary>
    /// Increm/decr. Importo amm. anticipato indeducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecamannoded { get; set; }

    /// <summary>
    /// incrrem/descrfondo amm. non deducibile accellerato (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecamacnoded { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. accell. (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecfoamac { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm.inf al minimo (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecfoamim { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. mannaia (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecfoamma { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. spesabile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_incrdecfoamspe { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. accell. (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civincrdecfoamac { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm.inf al minimo (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civincrdecfoamim { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. mannaia (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civincrdecfoamma { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. spesabile (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_civincrdecfoamspe { get; set; }
}
