using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "me_codcace", "me_codcesp", "me_tipork", "me_meriga", "codditt")]
[Table("TTCALAMM")]
public partial class TTCALAMM
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. categoria
    /// </summary>
    [Key]
    public short me_codcace { get; set; }

    /// <summary>
    /// Cod. cespite
    /// </summary>
    [Key]
    public int me_codcesp { get; set; }

    /// <summary>
    /// Tipo ammort. applicato (1=norm.,2=antic.,3=acc.,4=ridotto) fiscale
    /// </summary>
    public short me_tipoamm { get; set; }

    /// <summary>
    /// Tipo ammort. applicato (1=norm.,2=antic.,3=acc.,4=ridotto) civil.
    /// </summary>
    public short me_civtipoamm { get; set; }

    /// <summary>
    /// Aliq. di ammortamento applicata (fiscale) usato solo da cecalc
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_aliq { get; set; }

    /// <summary>
    /// Aliq. amm. anticipato (fiscale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_aliqant { get; set; }

    /// <summary>
    /// Aliq. di ammortamento applicata (civil.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_civaliq { get; set; }

    /// <summary>
    /// Aliq. amm. anticipato (civil.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_civaliqant { get; set; }

    /// <summary>
    /// valore precedente all&apos;operazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_valore { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. normale (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamm { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. anticipato (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamant { get; set; }

    /// <summary>
    /// Importo amm. deducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_ammded { get; set; }

    /// <summary>
    /// Importo amm. indeducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amnoded { get; set; }

    /// <summary>
    /// Importo amm. indeducibile in futuro cioè ammortamento preso (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amnodedf { get; set; }

    /// <summary>
    /// valore residuo successivo all&apos;operazione (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_valres { get; set; }

    /// <summary>
    /// valore precedente all&apos;operazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civvalore { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. normale (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamm { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. anticipato (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamant { get; set; }

    /// <summary>
    /// valore residuo successivo (civil.) .....fin qui 8.0
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civvalres { get; set; }

    /// <summary>
    /// ## prezzo di cessione ###
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_plusval { get; set; }

    /// <summary>
    /// Incremento minusvalenze (fiscale.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_minusval { get; set; }

    /// <summary>
    /// Incremento plusvalenze non tassabili (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_plusvaltas { get; set; }

    /// <summary>
    /// Incremento minusvalenze non deducibili (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_minusnoded { get; set; }

    /// <summary>
    /// ## prezzo di cessione civilitico ###
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civplusval { get; set; }

    /// <summary>
    /// Incremento minusvalenze (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civminusval { get; set; }

    /// <summary>
    /// quantità (per acqisto, vendita, ecc.) ...
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_quant { get; set; }

    /// <summary>
    /// Aliq. di ammortamento normale applicabile (fiscale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_aliqnorm { get; set; }

    /// <summary>
    /// Importo amm. anticipato indeducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amannoded { get; set; }

    /// <summary>
    /// se trattasi di amm. ridotto, è inferiore al minimo ? S/N (.. fin qui ...)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string me_ridinfmin { get; set; } = null!;

    /// <summary>
    /// valore residuo precedente all&apos;ammortamento  (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_valresprec { get; set; }

    /// <summary>
    /// valore residuo precedente all&apos;ammortamento  (civilistico)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civvalresprec { get; set; }

    /// <summary>
    /// . fondo amm. normale  precedente(fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foammprec { get; set; }

    /// <summary>
    ///  fondo amm. anticipato precedente (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamantprec { get; set; }

    /// <summary>
    /// importo precednte ammortamento perso (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amnodedfprec { get; set; }

    /// <summary>
    /// data movimento originario : solo per tipork A e P
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? me_medatreg { get; set; }

    /// <summary>
    /// fondo amm. normale  precedente(civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoammprec { get; set; }

    /// <summary>
    /// fondo amm. anticipato precedente (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamantprec { get; set; }

    /// <summary>
    /// Status precednte cespite (1=in uso 2=estinto 3=ceduto 4=disinvestito 5=non ancora in uso) (da anacesp, poi aggiornato)
    /// </summary>
    public short me_statusprec { get; set; }

    /// <summary>
    /// Status precednte cespite (1=in uso 2=estinto 3=ceduto 4=disinvestito 5=non ancora in uso) (da anacesp, poi aggiornato) civilistico
    /// </summary>
    public short me_civstatusprec { get; set; }

    /// <summary>
    /// tipo rk  : A=ammortamento di beni ceduti/eliminati  P=plusvalenza/minusvalenza R=ammortmaento classico
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string me_tipork { get; set; } = null!;

    /// <summary>
    /// Identificativo riga di movcesp relativo alla cessione (totale o parziale): solo per tipork = &apos;A&apos; e &apos;P&apos;
    /// </summary>
    [Key]
    public int me_meriga { get; set; }

    /// <summary>
    /// Incremento/decr. valore cespite (fiscale) per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_valorepl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. normale (fiscale)per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foammpl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. anticipato (fiscale)per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamantpl { get; set; }

    /// <summary>
    /// Incremento plusvalenze (fiscale)per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_plusvalpl { get; set; }

    /// <summary>
    /// Incremento minusvalenze (fiscale.)per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_minusvalpl { get; set; }

    /// <summary>
    /// Incremento plusvalenze non tassabili (fiscale)per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_plusvaltaspl { get; set; }

    /// <summary>
    /// Incremento minusvalenze non deducibili (fiscale)per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_minusnodedpl { get; set; }

    /// <summary>
    /// Incremento/decr. valore cespite (civil.) per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civvalorepl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. normale (civ.)per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoammpl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. anticipato (civ)per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamantpl { get; set; }

    /// <summary>
    /// Incremento plusvalenze (civ)per plusvalenze/minusvalenze
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civplusvalpl { get; set; }

    /// <summary>
    /// Incremento minusvalenze (civ)per plusvalenze/minusvalenze.....
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civminusvalpl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. accell. (fiscale) per plus/minus
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamacpl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm.inf al minimo (fiscale)per plus/minus
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamimpl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. mannaia (fiscale)per plus/minus
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foammapl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. spesabile (fiscale)per plus/minus
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamspepl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. accell. (civ)per plus/minus
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamacpl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm.inf al minimo (civ)per plus/minus
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamimpl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. mannaia (civ)per plus/minus
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoammapl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. spesabile (civ)per plus/minus ./////
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamspepl { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. accell. (fiscale) (per il calc. ammortamenti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamac { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm.inf al minimo (fiscale) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamim { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. mannaia (fiscale) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamma { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. spesabile (fiscale) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamspe { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. non deducibile accellerato (fiscale) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amacnoded { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. accell. (civ) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamac { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm.inf al minimo (civ) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamim { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. mannaia (civ) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamma { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. spesabile (civ) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamspe { get; set; }

    /// <summary>
    /// importo preced.  fondo amm. accell. (fiscale) (per il calc. ammortamenti)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamacprec { get; set; }

    /// <summary>
    /// importo preced. fondo amm.inf al minimo (fiscale) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamimprec { get; set; }

    /// <summary>
    /// importo preced. fondo amm. mannaia (fiscale) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foammaprec { get; set; }

    /// <summary>
    /// importo preced. fondo amm. spesabile (fiscale) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamspeprec { get; set; }

    /// <summary>
    /// importo preced.. fondo amm. non deducibile accellerato (fiscale) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amacnodedprec { get; set; }

    /// <summary>
    /// importo preced.. fondo amm. accell. (civ) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamacprec { get; set; }

    /// <summary>
    /// importo preced.. fondo amm.inf al minimo (civ) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamimprec { get; set; }

    /// <summary>
    /// importo preced.. fondo amm. mannaia (civ) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoammaprec { get; set; }

    /// <summary>
    /// importo preced.. fondo amm. spesabile (civ) (idem)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamspeprec { get; set; }

    /// <summary>
    /// Importo preced. amm. indeducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amnodedprec { get; set; }

    /// <summary>
    /// Importo preced. amm. indeducibile antic. (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amannodedprec { get; set; }

    /// <summary>
    /// increm/decr. amm. indeducibile (fiscale) per plus/minus
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amnodedpl { get; set; }

    /// <summary>
    /// increm/decr. amm. indeducibile antic. (fiscale) per plus/minus
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amannodedpl { get; set; }

    /// <summary>
    /// increm/decr. amm. indeducibile accell. (fiscale) per plus/minus
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amacnodedpl { get; set; }
}
