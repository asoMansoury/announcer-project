export function SplittingArrays(data:any[],column:number=3){
    var tmpResult = [];

    var columnsLength =   Math.ceil(data.length/column);
    var startIndex = 0;
    var endIndex = column;
    for (let index = 0; index < columnsLength; index++) {

        var slicedArray = data.slice(startIndex,endIndex);
        startIndex = endIndex;
        endIndex += column ;
        tmpResult.push(slicedArray);
    }
    return tmpResult;
}